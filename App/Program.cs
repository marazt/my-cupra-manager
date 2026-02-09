using App;
using App.Dtos;
using App.Logging;
using App.Middlewares;
using Management.Dtos;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;
using Microsoft.Extensions.Options;
using MudBlazor;
using MudBlazor.Services;
using Persistence;
using Serilog;
using Syncfusion.Blazor;
using Syncfusion.Licensing;

var builder = WebApplication.CreateBuilder(args);


builder.Services.Configure<DbConfigurationDto>(builder.Configuration.GetSection("ConnectionStrings"));
builder.Services.Configure<MyCupraCredentialsDto>(builder.Configuration.GetSection("AppConfig"));
builder.Services.AddSingleton(config => config.GetRequiredService<IOptions<MyCupraCredentialsDto>>().Value);
builder.Services.Configure<AppConfigDto>(builder.Configuration.GetSection("AppConfig"));
builder.Services.AddSingleton(config => config.GetRequiredService<IOptions<AppConfigDto>>().Value);
builder.Services.Configure<GoogleAuthDto>(builder.Configuration.GetSection("Authentication:Google"));
builder.Services.AddSingleton(config => config.GetRequiredService<IOptions<GoogleAuthDto>>().Value);

// Dependency injection
builder.ConfigureDI();

// Configure Serilog
builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration)

        // Console sink
        .WriteTo.Console()

        // Custom sink (from DI)
        .WriteTo.Sink(services.GetRequiredService<IMemoryCacheSink>());
});

// Health checks
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ManagementDbContext>();

// Add MudBlazor services
builder.Services.AddMudServices(config =>
{
    config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomLeft;
    config.SnackbarConfiguration.PreventDuplicates = false;
    config.SnackbarConfiguration.NewestOnTop = false;
    config.SnackbarConfiguration.ShowCloseIcon = true;
    config.SnackbarConfiguration.VisibleStateDuration = 5000;
    config.SnackbarConfiguration.HideTransitionDuration = 500;
    config.SnackbarConfiguration.ShowTransitionDuration = 500;
    config.SnackbarConfiguration.SnackbarVariant = Variant.Filled;
});

// TODO: https://aws.amazon.com/blogs/modernizing-with-aws/how-to-load-net-configuration-from-aws-secrets-manager/
// TODO: Healthcheck path
// TODO: refactoring

// Add authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme,
        options =>
        {
            options.Cookie.HttpOnly = true;
            options.Cookie.Name = CookieAuthenticationDefaults.AuthenticationScheme;
            options.ExpireTimeSpan = TimeSpan.FromHours(1);
        })
    .AddGoogle(options =>
    {
        var authConfig = builder.Configuration.GetSection("Authentication:Google").Get<GoogleAuthDto>()!;
        options.ClientId = authConfig.ClientId;
        options.ClientSecret = authConfig.ClientSecret;
        options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.AuthorizationEndpoint = authConfig.AuthorizationEndpoint;
        options.CallbackPath = Constants.GoogleCallbackPath;
        options.AccessDeniedPath = Constants.AccessDeniedPath;
    });

// Add authentication state provider
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<AuthenticationStateProvider, ServerAuthenticationStateProvider>();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSyncfusionBlazor();

var app = builder.Build();

// Middlewares
app.UseMiddleware<ExceptionMiddleware>();

// setup database
{
    await app.ConfigureDb();
}

var appConfig = app.Services.GetService<AppConfigDto>()!;
SyncfusionLicenseProvider.RegisterLicense(appConfig.SyncfusionLicenseKey);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error", true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.MapRazorComponents<App.Components.App>()
    .AddInteractiveServerRenderMode();

// Enable authentication and authorization
app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

await app.RunAsync();
