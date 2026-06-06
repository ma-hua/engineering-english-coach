using System.Text.Json.Serialization;
using EngineeringEnglishCoach.Api.Middleware;
using EngineeringEnglishCoach.Api.Realtime;
using EngineeringEnglishCoach.Application;
using EngineeringEnglishCoach.Infrastructure;
using EngineeringEnglishCoach.Infrastructure.Data;
using EngineeringEnglishCoach.Infrastructure.Data.Seeding;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ─── Services ──────────────────────────────────────────────────────────────────

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Engineering English Coach API",
        Version = "v1",
        Description = "API for the Engineering English Coach application"
    });
});
builder.Services.AddSingleton<QwenRealtimeSpeechProxy>();

// Clean Architecture layers
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

// CORS — allow Angular dev server
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularDev", policy =>
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyMethod()
            .AllowAnyHeader());
});

// Health check
builder.Services.AddHealthChecks();

// ─── Middleware pipeline ────────────────────────────────────────────────────────

var app = builder.Build();

// Seed database on startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    await SeedData.SeedAsync(dbContext, logger, app.Environment.ContentRootPath);
}

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseWebSockets();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Engineering English Coach API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.UseCors("AngularDev");
app.UseAuthorization();

app.Map("/ws/speech/realtime", async context =>
{
    if (!context.WebSockets.IsWebSocketRequest)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsync("WebSocket request expected.");
        return;
    }

    using var webSocket = await context.WebSockets.AcceptWebSocketAsync();
    var proxy = context.RequestServices.GetRequiredService<QwenRealtimeSpeechProxy>();
    await proxy.ProxyAsync(webSocket, context.RequestAborted);
});

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

// Expose for integration tests
public partial class Program { }
