using AspNetCoreRateLimit;
using RSMS.API.Extensions;
using RSMS.API.Middleware;
using RSMS.API.Services;
using RSMS.Application;
using RSMS.Application.Common.Interfaces;
using RSMS.Infrastructure;
using RSMS.API.Hubs;
using RSMS.Infrastructure.Identity;
using RSMS.Infrastructure.Persistence.Seed;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Bootstrap Serilog from configuration. Replaces the default ASP.NET Core
// logging providers so all logs flow through the configured sinks.
builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext());

// MVC + JSON
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.AddProblemDetails();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

// Cross-cutting infrastructure registered as separate extension methods
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddCorsConfigured(builder.Configuration);
builder.Services.AddApiVersioningConfigured();
builder.Services.AddSwaggerWithJwt();
builder.Services.AddRateLimitingConfigured(builder.Configuration);

// SignalR
builder.Services.AddSignalR();

// Composition root: Application + Infrastructure layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddIdentityServices(builder.Configuration);

var app = builder.Build();

// ----- Middleware pipeline (order matters) -----

// 1. Global exception handler — must be first to catch everything below.
app.UseMiddleware<ExceptionHandlingMiddleware>();

// 2. Correlation id — set before logging so logs are tagged.
app.UseMiddleware<CorrelationIdMiddleware>();

// 3. Serilog request logging (structured per-request log line).
app.UseSerilogRequestLogging(options =>
{
    options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
});

// 4. Performance monitor — logs slow requests (> 500ms).
app.UseMiddleware<PerformanceMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "RSMS API v1");
        options.RoutePrefix = "swagger";
    });
}
else
{
    // Only enforce HTTPS outside dev. In dev we run plain HTTP via launchSettings,
    // and UseHttpsRedirection would warn "Failed to determine the https port".
    app.UseHttpsRedirection();
}

app.UseCors(CorsExtensions.AngularClientPolicy);

// 5. Rate limiting — applies before auth so we can throttle anonymous attempts.
app.UseIpRateLimiting();

// 6. Auth
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<RfidHub>("/hubs/rfid");

// Seed default roles, admin user, and master data on startup.
using (var scope = app.Services.CreateScope())
{
    await DataSeeder.SeedAsync(scope.ServiceProvider);
}

try
{
    Log.Information("Starting RSMS API");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "RSMS API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
