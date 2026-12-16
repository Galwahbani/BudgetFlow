using System.Security.Claims;
using SkiaSharp;

namespace BudgetFlow.Web.Services;

public sealed class ProfilePhotoStore(Func<Guid, string> photoPath)
{
    public const int MaxBytes = 2 * 1024 * 1024;

    private static readonly SemaphoreSlim ProcessingGate = new(2, 2);

    public bool HasPhoto(ClaimsPrincipal principal)
    {
        return principal.Identity?.IsAuthenticated == true
            && Guid.TryParse(
                principal.FindFirstValue(ClaimTypes.NameIdentifier),
                out var id)
            && id != Guid.Empty
            && File.Exists(photoPath(id));
    }

    public async Task<byte[]?> ReadAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var path = photoPath(userId);

        if (!File.Exists(path))
            return null;

        return await File.ReadAllBytesAsync(
            path, cancellationToken);
    }

    public void Remove(Guid userId)
    {
        var path = photoPath(userId);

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

    public async Task SaveAsync(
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

            var path = photoPath(userId);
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
