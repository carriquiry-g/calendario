using GastonCalendarApi.Services;
using GastonCalendarApi.Models;
using GastonCalendarApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Configuration
builder.Services.Configure<GoogleCalendarConfig>(
    builder.Configuration.GetSection("GoogleCalendar"));
builder.Services.Configure<SecurityConfig>(
    builder.Configuration.GetSection("Security"));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Security-focused CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("SecureCors", policy =>
    {
        if (builder.Environment.IsDevelopment())
        {
            policy.WithOrigins("http://localhost:5000", "http://127.0.0.1:5000")
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        }
        else
        {
            // Production: Allow Vercel domains and custom domains
            policy.SetIsOriginAllowed(origin =>
                {
                    if (string.IsNullOrEmpty(origin)) return false;

                    return origin.EndsWith(".vercel.app", StringComparison.OrdinalIgnoreCase) ||
                           origin.EndsWith(".vercel.com", StringComparison.OrdinalIgnoreCase) ||
                           origin == Environment.GetEnvironmentVariable("FRONTEND_URL");
                })
                .AllowAnyMethod()
                .AllowAnyHeader();
        }
    });
});

// HTTP Client with timeout and retry policy
builder.Services.AddHttpClient("GoogleCalendar", client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.Add("User-Agent", "GastonCalendarApp/1.0");
});

// Services
builder.Services.AddSingleton<CacheService>();
builder.Services.AddScoped<GoogleCalendarService>();
builder.Services.AddScoped<StatusService>();
builder.Services.AddHostedService<CacheCleanupService>();

// Add health checks
builder.Services.AddHealthChecks();

var app = builder.Build();

// Add security headers
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["X-XSS-Protection"] = "1; mode=block";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

    if (!app.Environment.IsDevelopment())
    {
        context.Response.Headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains";
    }

    await next();
});

app.UseMiddleware<RateLimitingMiddleware>();

app.UseCors("SecureCors");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    // Redirect HTTP to HTTPS in production
    app.UseHttpsRedirection();
}

// Health check endpoint
app.MapHealthChecks("/health");

// Main API endpoint with request validation
app.MapGet("/api/status", async (StatusService statusService, ILogger<Program> logger) =>
{
    try
    {
        var status = await statusService.GetCurrentStatusAsync();
        return Results.Ok(status);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error processing status request");
        return Results.Problem(
            title: "Error interno del servidor",
            detail: "No se pudo procesar la solicitud en este momento.",
            statusCode: 500
        );
    }
})
.WithName("GetStatus")
.WithOpenApi()
.WithSummary("Obtiene el estado actual de Gaston")
.WithDescription("Devuelve si Gaston debería estar trabajando o estudiando en este momento");

var port = builder.Environment.IsDevelopment() ? 8080 :
           int.Parse(Environment.GetEnvironmentVariable("PORT") ?? "8080");

app.Run($"http://0.0.0.0:{port}");
