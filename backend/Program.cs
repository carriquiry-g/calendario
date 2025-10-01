using GastonCalendarApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddHttpClient("GoogleCalendar");
builder.Services.AddScoped<GoogleCalendarService>();
builder.Services.AddScoped<StatusService>();

var app = builder.Build();

app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/api/status", async (StatusService statusService) =>
{
    var status = await statusService.GetCurrentStatusAsync();
    return Results.Ok(status);
})
.WithName("GetStatus")
.WithOpenApi();

app.Run("http://0.0.0.0:8080");
