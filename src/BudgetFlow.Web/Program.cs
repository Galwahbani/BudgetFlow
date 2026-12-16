using Microsoft.AspNetCore.Antiforgery;
using System.Globalization;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Localization;
using System.Security.Claims;
using System.Collections.Concurrent;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.DataProtection;
using System.Threading.RateLimiting;
using BudgetFlow.Application;
using BudgetFlow.Infrastructure;
using BudgetFlow.Web.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Request start/finish and model-binding diagnostics can include query or form values.
builder.Logging.AddFilter("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.Warning);
builder.Logging.AddFilter("Microsoft.AspNetCore.Mvc.ModelBinding", LogLevel.Warning);

// Localization infrastructure.
var formattingCulture = CultureInfo.CurrentCulture;

builder.Services.AddLocalization(options =>
    options.ResourcesPath = "Resources");

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture(
        formattingCulture,
        CultureInfo.GetCultureInfo("de-DE"));

    // Preserve existing financial input parsing.
    options.SupportedCultures = new[] { formattingCulture };

    options.SupportedUICultures = new[]
    {
        CultureInfo.GetCultureInfo("de-DE"),
        CultureInfo.GetCultureInfo("en-GB"),
        CultureInfo.GetCultureInfo("ar")
    };

    options.RequestCultureProviders.Clear();

    options.RequestCultureProviders.Add(
        new CookieRequestCultureProvider());
});

// Add services to the container.
var onlineMode = builder.Configuration.GetValue<bool>(
    "BudgetFlow:OnlineMode");

var behindLocalProxy = onlineMode &&
    builder.Configuration.GetValue<bool>(
        "BudgetFlow:BehindLocalProxy");

if (behindLocalProxy)
{
    builder.Services.Configure<ForwardedHeadersOptions>(options =>
    {
        options.ForwardedHeaders =
            ForwardedHeaders.XForwardedFor |
            ForwardedHeaders.XForwardedProto;

        options.ForwardLimit = 1;

        options.KnownIPNetworks.Clear();
        options.KnownProxies.Clear();

        options.KnownProxies.Add(IPAddress.Loopback);
        options.KnownProxies.Add(IPAddress.IPv6Loopback);
    });
}

var privateData = Path.Combine(
    builder.Environment.ContentRootPath, "App_Data");
var accountFiles = new AccountFiles(builder.Environment.ContentRootPath);
builder.Services.AddSingleton(new ProfilePhotoStore(accountFiles.PhotoPath));

if (onlineMode)
{
    builder.Services.AddSingleton(accountFiles);
    builder.Services.AddScoped<IFinancialExport, FinancialExport>();
    builder.Services.AddScoped<IAccountDeletionService, AccountDeletionService>();
    builder.Services.AddScoped<AccountCleanup>();
    builder.Services.AddScoped<IAccountCleanup>(services =>
        services.GetRequiredService<AccountCleanup>());
    builder.Services.AddHostedService<AccountCleanupWorker>();

    Directory.CreateDirectory(privateData);
    Directory.CreateDirectory(Path.Combine(privateData, "users"));

    builder.Services.AddAntiforgery(options =>
    {
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
    });

    var dataProtection = builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(
            Path.Combine(privateData, "keys")))
        .SetApplicationName("BudgetFlow.Online");

    var certificatePath = builder.Configuration[
        "BudgetFlow:DataProtectionCertificatePath"];

    var privateKeyPath = builder.Configuration[
        "BudgetFlow:DataProtectionPrivateKeyPath"];

    var certificatePassword = builder.Configuration[
        "BudgetFlow:DataProtectionCertificatePassword"];

    bool certificateConfigured =
        !string.IsNullOrWhiteSpace(certificatePath) ||
        !string.IsNullOrWhiteSpace(privateKeyPath) ||
        !string.IsNullOrEmpty(certificatePassword);

    if (certificateConfigured || behindLocalProxy)
    {
        if (string.IsNullOrWhiteSpace(certificatePath) ||
            string.IsNullOrWhiteSpace(privateKeyPath) ||
            string.IsNullOrEmpty(certificatePassword))
        {
            throw new InvalidOperationException(
                "Data Protection certificate configuration is incomplete.");
        }

        var certificate = X509Certificate2.CreateFromEncryptedPemFile(
            certificatePath,
            certificatePassword,
            privateKeyPath);

        dataProtection.ProtectKeysWithCertificate(certificate);
    }

    builder.Services.AddRateLimiter(options =>
    {
        options.RejectionStatusCode = 429;

        options.GlobalLimiter =
            PartitionedRateLimiter.Create<HttpContext, string>(context =>
            {
                if (HttpMethods.IsPost(context.Request.Method) &&
                    context.Request.Path.StartsWithSegments("/Account"))
                {
                    return RateLimitPartition.GetFixedWindowLimiter(
                        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 30,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0
                        });
                }

                if (HttpMethods.IsPost(context.Request.Method) &&
                    context.Request.Path.StartsWithSegments("/language"))
                {
                    return RateLimitPartition.GetFixedWindowLimiter(
                        "language:" +
                        (context.Connection.RemoteIpAddress?.ToString()
                            ?? "unknown"),
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 60,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0
                        });
                }

                return RateLimitPartition.GetNoLimiter("other");
            });
    });
}

builder.Services.AddRazorPages(options =>
{
    if (onlineMode)
    {
        options.Conventions.AuthorizeFolder("/");
        options.Conventions.AllowAnonymousToPage("/Account/Login");
        options.Conventions.AllowAnonymousToPage("/Account/Register");
        options.Conventions.AllowAnonymousToPage("/Error");
        options.Conventions.AllowAnonymousToPage("/Privacy");
        options.Conventions.AllowAnonymousToPage("/Help");
    }
});

// Register local SQLite persistence.
var connectionString = new SqliteConnectionStringBuilder
{
    DataSource = Path.Combine(
        builder.Environment.ContentRootPath, "budgetflow.db"),
    ForeignKeys = true
}.ToString();

builder.Services.AddHttpContextAccessor();

builder.Services.AddDbContext<BudgetFlowDbContext>((services, options) =>
{
    if (!onlineMode)
    {
        options.UseSqlite(connectionString);
        return;
    }

    var context = services
        .GetRequiredService<IHttpContextAccessor>()
        .HttpContext;

    if (context?.User.Identity?.IsAuthenticated != true ||
        !Guid.TryParse(
            context.User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId) ||
        userId == Guid.Empty)
    {
        throw new InvalidOperationException(
            "An authenticated account is required.");
    }

    var personalConnection = new SqliteConnectionStringBuilder
    {
        DataSource = accountFiles.DatabasePath(userId),
        ForeignKeys = true,
        Pooling = false
    }.ToString();

    options.UseSqlite(personalConnection);
});

// Authentication data is stored separately from financial data.
var accountConnectionString = new SqliteConnectionStringBuilder
{
    DataSource = Path.Combine(
        builder.Environment.ContentRootPath,
        "App_Data", "accounts.db"),
    ForeignKeys = true
}.ToString();

builder.Services.AddDbContext<AccountDbContext>(options =>
    options.UseSqlite(accountConnectionString));

builder.Services.AddIdentity<IdentityUser<Guid>, IdentityRole<Guid>>(options =>
{
    options.Password.RequiredLength = 12;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;

    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
})
.AddEntityFrameworkStores<AccountDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
    options.Cookie.Name = "__Host-BudgetFlow";
    options.Cookie.Path = "/";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromHours(4);
    options.SlidingExpiration = false;
});

builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IBudgetRepository, BudgetRepository>();
builder.Services.AddScoped<ISavingsGoalRepository, SavingsGoalRepository>();

// Register application services.
builder.Services.AddScoped<TransactionService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<OverviewService>();
builder.Services.AddScoped<ForecastService>();
builder.Services.AddScoped<BudgetService>();
builder.Services.AddScoped<SavingsGoalService>();



var app = builder.Build();

if (behindLocalProxy)
{
    app.UseForwardedHeaders();

    app.Use(async (context, next) =>
    {
        if (!context.Request.IsHttps)
        {
            context.Response.StatusCode = 400;
            return;
        }

        await next();
    });
}

// Provision each personal database once per application run.
// Serialize initial migrations to avoid concurrent initialization.
var initializedDatabases = new ConcurrentDictionary<Guid, byte>();
var migrationLock = new SemaphoreSlim(1, 1);

// Apply existing database migrations at startup.
using (var scope = app.Services.CreateScope())
{
    if (onlineMode)
    {
        var accounts = scope.ServiceProvider
            .GetRequiredService<AccountDbContext>();

        await accounts.Database.MigrateAsync();
    }
    else
    {
        var dbContext = scope.ServiceProvider
            .GetRequiredService<BudgetFlowDbContext>();

        await dbContext.Database.MigrateAsync();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRequestLocalization();

app.UseRouting();

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";

    if (onlineMode &&
        context.GetEndpoint()?.Metadata
            .GetMetadata<PageActionDescriptor>() is not null)
    {
        context.Response.Headers.CacheControl = "no-store";
    }

    await next();
});

if (onlineMode)
    app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

var accountLocks =
    new ConcurrentDictionary<Guid, SemaphoreSlim>();

app.Use(async (context, next) =>
{
    if (!onlineMode ||
        context.User.Identity?.IsAuthenticated != true ||
        context.GetEndpoint()?.Metadata
            .GetMetadata<PageActionDescriptor>() is null)
    {
        await next();
        return;
    }

    if (!Guid.TryParse(
        context.User.FindFirstValue(ClaimTypes.NameIdentifier),
        out var accountId) || accountId == Guid.Empty)
    {
        await context.SignOutAsync(
            IdentityConstants.ApplicationScheme);

        await context.ChallengeAsync(
            IdentityConstants.ApplicationScheme);

        return;
    }

    var gate = accountLocks.GetOrAdd(
        accountId, _ => new SemaphoreSlim(1, 1));

    await gate.WaitAsync(context.RequestAborted);

    try
    {
        var signIn = context.RequestServices
            .GetRequiredService<SignInManager<IdentityUser<Guid>>>();

        var account = await signIn.ValidateSecurityStampAsync(
            context.User);

        if (account is null || account.Id != accountId)
        {
            await context.SignOutAsync(
                IdentityConstants.ApplicationScheme);

            await context.ChallengeAsync(
                IdentityConstants.ApplicationScheme);

            return;
        }

        await next();
    }
    finally
    {
        gate.Release();
    }
});


app.Use(async (context, next) =>
{
    var page = context.GetEndpoint()?.Metadata
        .GetMetadata<PageActionDescriptor>();

    if (page is not null)
    {
        bool isAccountPage = page.ViewEnginePath
            .StartsWith("/Account/", StringComparison.Ordinal);

        if (!onlineMode && isAccountPage)
        {
            context.Response.StatusCode = 404;
            return;
        }

        if (onlineMode)
        {
            context.Response.Headers.CacheControl = "no-store";

            if ((!isAccountPage && page.ViewEnginePath is not ("/Error" or "/Privacy" or "/Help")) ||
                page.ViewEnginePath == "/Account/Profile")
            {
                if (context.User.Identity?.IsAuthenticated != true ||
                    !Guid.TryParse(
                        context.User.FindFirstValue(ClaimTypes.NameIdentifier),
                        out var userId) ||
                    userId == Guid.Empty)
                {
                    await context.ChallengeAsync(
                        IdentityConstants.ApplicationScheme);
                    return;
                }

                var users = context.RequestServices
                    .GetRequiredService<UserManager<IdentityUser<Guid>>>();

                var account = await users.GetUserAsync(context.User);

                if (account is null || account.Id != userId)
                {
                    await context.SignOutAsync(
                        IdentityConstants.ApplicationScheme);

                    await context.ChallengeAsync(
                        IdentityConstants.ApplicationScheme);

                    return;
                }

                if (!initializedDatabases.ContainsKey(userId))
                {
                    await migrationLock.WaitAsync(
                        context.RequestAborted);

                    try
                    {
                        if (!initializedDatabases.ContainsKey(userId))
                        {
                            var database = context.RequestServices
                                .GetRequiredService<BudgetFlowDbContext>();

                            await database.Database.MigrateAsync(
                                context.RequestAborted);

                            initializedDatabases.TryAdd(userId, 0);
                        }
                    }
                    finally
                    {
                        migrationLock.Release();
                    }
                }
            }
        }
    }

    await next();
});

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.MapPost("/language", async (
    HttpContext context, IAntiforgery antiforgery) =>
{
    if (!context.Request.HasFormContentType)
        return Results.BadRequest();

    try
    {
        await antiforgery.ValidateRequestAsync(context);
    }
    catch (AntiforgeryValidationException)
    {
        return Results.BadRequest();
    }

    var form = await context.Request.ReadFormAsync();
    var culture = form["culture"].ToString();
    var returnUrl = form["returnUrl"].ToString();

    if (culture is not ("de-DE" or "en-GB" or "ar"))
        return Results.BadRequest();

    // Permit only local redirect destinations.
    if (string.IsNullOrEmpty(returnUrl) ||
        !returnUrl.StartsWith("/") ||
        returnUrl.StartsWith("//") ||
        returnUrl.Contains('\\') ||
        returnUrl.Any(char.IsControl))
    {
        returnUrl = "/";
    }

    context.Response.Cookies.Append(
        CookieRequestCultureProvider.DefaultCookieName,
        CookieRequestCultureProvider.MakeCookieValue(
            new RequestCulture(
                CultureInfo.CurrentCulture,
                CultureInfo.GetCultureInfo(culture))),
        new CookieOptions
        {
            Path = "/",
            Expires = DateTimeOffset.UtcNow.AddYears(1),
            HttpOnly = true,
            Secure = context.Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            IsEssential = true
        });

    context.Response.Headers.CacheControl = "no-store";

    return Results.LocalRedirect(returnUrl);
}).AllowAnonymous();

app.Run();
