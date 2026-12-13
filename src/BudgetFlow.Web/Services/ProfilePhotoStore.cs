using System.Security.Claims;
using SkiaSharp;

namespace BudgetFlow.Web.Services;

public static class ProfilePhotoStore
{
    public const int MaxBytes = 2 * 1024 * 1024;

    private static readonly SemaphoreSlim ProcessingGate = new(2, 2);

    private static string PhotoPath(
        IWebHostEnvironment environment, Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("Invalid account ID.");

        return Path.Combine(
            environment.ContentRootPath,
            "App_Data", "avatars",
            userId.ToString("N") + ".jpg");
    }

    public static bool HasPhoto(
        ClaimsPrincipal principal,
        IWebHostEnvironment environment)
    {
        return principal.Identity?.IsAuthenticated == true
            && Guid.TryParse(
                principal.FindFirstValue(ClaimTypes.NameIdentifier),
                out var id)
            && id != Guid.Empty
            && File.Exists(PhotoPath(environment, id));
    }

    public static async Task<byte[]?> ReadAsync(
        IWebHostEnvironment environment,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var path = PhotoPath(environment, userId);

        if (!File.Exists(path))
            return null;

        return await File.ReadAllBytesAsync(
            path, cancellationToken);
    }

    public static void Remove(
        IWebHostEnvironment environment, Guid userId)
    {
        var path = PhotoPath(environment, userId);

        try
        {
            File.Delete(path + ".tmp");
            File.Delete(path);
        }
        catch (DirectoryNotFoundException)
        {
            // No avatar directory exists if no photo has been uploaded.
            // There is nothing to remove.
        }
    }

    public static async Task SaveAsync(
        IWebHostEnvironment environment,
        Guid userId,
        IFormFile photo,
        CancellationToken cancellationToken)
    {
        if (photo.Length <= 0 || photo.Length > MaxBytes)
            throw new InvalidDataException(
                "Das Profilbild darf maximal 2 MB groß sein.");

        await ProcessingGate.WaitAsync(cancellationToken);

        try
        {
            using var stream = photo.OpenReadStream();
            using var codec = SKCodec.Create(stream);

            if (codec is null ||
                codec.EncodedFormat is not (
                    SKEncodedImageFormat.Jpeg or
                    SKEncodedImageFormat.Png or
                    SKEncodedImageFormat.Webp))
            {
                throw new InvalidDataException(
                    "Bitte wähle ein gültiges JPG-, PNG- oder WebP-Bild.");
            }

            var width = codec.Info.Width;
            var height = codec.Info.Height;

            if (width <= 0 || height <= 0 ||
                width > 6000 || height > 6000 ||
                (long)width * height > 20_000_000)
            {
                throw new InvalidDataException(
                    "Die Bildauflösung ist zu groß.");
            }

            var info = new SKImageInfo(
                width, height,
                SKColorType.Rgba8888,
                SKAlphaType.Premul);

            using var bitmap = new SKBitmap(info);

            var decodeResult = codec.GetPixels(
                info, bitmap.GetPixels());

            if (decodeResult != SKCodecResult.Success)
                throw new InvalidDataException(
                    "Das Bild konnte nicht gelesen werden.");

            using var output = new SKBitmap(
                256, 256,
                SKColorType.Rgba8888,
                SKAlphaType.Opaque);

            using (var canvas = new SKCanvas(output))
            {
                canvas.Clear(SKColors.White);
                canvas.Translate(128, 128);

                // Respect the original camera orientation.
                switch (codec.EncodedOrigin)
                {
                    case SKEncodedOrigin.TopRight:
                        canvas.Scale(-1, 1);
                        break;
                    case SKEncodedOrigin.BottomRight:
                        canvas.RotateDegrees(180);
                        break;
                    case SKEncodedOrigin.BottomLeft:
                        canvas.Scale(1, -1);
                        break;
                    case SKEncodedOrigin.LeftTop:
                        canvas.RotateDegrees(90);
                        canvas.Scale(1, -1);
                        break;
                    case SKEncodedOrigin.RightTop:
                        canvas.RotateDegrees(90);
                        break;
                    case SKEncodedOrigin.RightBottom:
                        canvas.RotateDegrees(90);
                        canvas.Scale(-1, 1);
                        break;
                    case SKEncodedOrigin.LeftBottom:
                        canvas.RotateDegrees(270);
                        break;
                }

                float side = Math.Min(width, height);
                float left = (width - side) / 2f;
                float top = (height - side) / 2f;

                var source = new SKRect(
                    left, top, left + side, top + side);

                var destination = new SKRect(
                    -128, -128, 128, 128);

                canvas.DrawBitmap(
                    bitmap, source, destination,
                    new SKSamplingOptions(SKFilterMode.Linear));

                canvas.Flush();
            }

            // Encode fresh pixels instead of retaining the
            // original image, filename or EXIF metadata.
            using var encoded = output.Encode(
                SKEncodedImageFormat.Jpeg, 88);

            if (encoded is null)
                throw new InvalidDataException(
                    "Das Profilbild konnte nicht verarbeitet werden.");

            var path = PhotoPath(environment, userId);
            var temporary = path + ".tmp";

            Directory.CreateDirectory(
                Path.GetDirectoryName(path)!);

            try
            {
                await File.WriteAllBytesAsync(
                    temporary, encoded.ToArray(),
                    cancellationToken);

                File.Move(temporary, path, overwrite: true);
            }
            finally
            {
                File.Delete(temporary);
            }
        }
        finally
        {
            ProcessingGate.Release();
        }
    }
}
