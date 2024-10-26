using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;


public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    private const string API_KEY_HEADER_NAME = "X-API-KEY";

    public ApiKeyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IConfiguration configuration)
    {

        // Permite solicitudes preflight
        if (context.Request.Method == HttpMethods.Options)
        {
            context.Response.Headers.Add("Access-Control-Allow-Origin", "https://sgp-app.vercel.app");
            context.Response.Headers.Add("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
            context.Response.Headers.Add("Access-Control-Allow-Headers", "Content-Type, Authorization, X-API-KEY");
            context.Response.Headers.Add("Access-Control-Allow-Credentials", "true");
            context.Response.StatusCode = StatusCodes.Status204NoContent;
            return;
        }

        // Verificar si la solicitud es para Swagger
        var path = context.Request.Path;
        if (path.StartsWithSegments("/swagger") || path.StartsWithSegments("/swagger/index.html"))
        {
            await _next(context);
            return;
        }

        // Verificar si la solicitud es para Swagger

        // Permitir solicitudes de negociación de SignalR sin API Key
        if (path.StartsWithSegments("/api/notifications/negotiate"))
        {
            await _next(context);
            return;
        }

        // Obtiene la API Key del appsettings
        var apiKey = configuration.GetValue<string>("ApiKey");

        // Verifica si la solicitud tiene el header correcto
        if (!context.Request.Headers.TryGetValue(API_KEY_HEADER_NAME, out var extractedApiKey) || extractedApiKey != apiKey)
        {
            context.Response.StatusCode = 401; // Unauthorized
            await context.Response.WriteAsync("Unauthorized. Invalid API Key.");
            return;
        }

        await _next(context);
    }
}