using System.Net;
using System.Text.Json;
using ChemLens.Shared;

namespace ChemLens.API.Middleware;

public sealed class MaskedForbiddenMiddleware
{
    private readonly RequestDelegate _next;

    public MaskedForbiddenMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        await _next(context);
        if (context.Response.StatusCode != StatusCodes.Status403Forbidden ||
            context.Response.HasStarted)
        {
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(ApiResponse.Fail<object>("Not found", "NOT_FOUND"));
    }
}
