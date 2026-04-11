namespace RSMS.API.Extensions;

public static class CorsExtensions
{
    public const string AngularClientPolicy = "AngularClientPolicy";

    public static IServiceCollection AddCorsConfigured(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
            ?? new[] { "http://localhost:4200" };

        services.AddCors(options =>
        {
            options.AddPolicy(AngularClientPolicy, policy =>
            {
                policy
                    .WithOrigins(allowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials()
                    .WithExposedHeaders("X-Correlation-Id", "Token-Expired");
            });
        });

        return services;
    }
}
