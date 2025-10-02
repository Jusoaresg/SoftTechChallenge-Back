namespace SoftTechChallenge_Back.Middlewares;

public class ApiKeyMiddleware(RequestDelegate next, IConfiguration config)
{
    private readonly RequestDelegate _next = next;
    private const string API_KEY_HEADER = "Authorization";
    private readonly string _apiKey = config["ApiKey"] ?? throw new InvalidOperationException("A chave da API não foi configurada");

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue(API_KEY_HEADER, out var extractedApiKey) ||
            extractedApiKey != _apiKey)
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Unauthorized");
            return;
        }

        await _next(context);
    }
}
