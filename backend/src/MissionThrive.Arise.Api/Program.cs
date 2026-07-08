using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using MissionThrive.Arise.Application;
using MissionThrive.Arise.Application.Common;
using MissionThrive.Arise.Infrastructure;
using MissionThrive.Arise.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

const string CorsPolicyName = "AriseCorsPolicy";

builder.Services.Configure<RegistrationSettings>(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Honour X-Forwarded-* headers when running behind the nginx reverse proxy.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicyName, policy =>
    {
        var allowedOrigins = builder.Configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? Array.Empty<string>();

        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseForwardedHeaders();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // TLS is terminated by the reverse proxy in production, so only redirect in dev.
    app.UseHttpsRedirection();
}

app.UseCors(CorsPolicyName);

app.UseAuthorization();

app.MapControllers();

// Lightweight liveness endpoint for container/orchestrator health checks.
app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }));

// Apply pending EF Core migrations on startup (enabled by default; can be
// disabled with RunMigrationsOnStartup=false). Retries briefly so the API
// can start while the SQL Server container is still warming up.
if (app.Configuration.GetValue("RunMigrationsOnStartup", true))
{
    await ApplyMigrationsAsync(app);
}

app.Run();

static async Task ApplyMigrationsAsync(WebApplication app)
{
    var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("Startup.Migrations");
    const int maxAttempts = 10;

    for (var attempt = 1; attempt <= maxAttempts; attempt++)
    {
        try
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AriseDbContext>();
            await dbContext.Database.MigrateAsync();
            logger.LogInformation("Database migrations applied successfully.");
            return;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Migration attempt {Attempt}/{MaxAttempts} failed. Retrying in 5s...", attempt, maxAttempts);
            if (attempt == maxAttempts)
            {
                logger.LogError(ex, "Could not apply database migrations after {MaxAttempts} attempts.", maxAttempts);
                throw;
            }
            await Task.Delay(TimeSpan.FromSeconds(5));
        }
    }
}
