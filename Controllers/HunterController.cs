using Calculadora.Server.Services;

namespace Calculadora.Server.Controllers;

public static class HunterController
{
    public static IEndpointRouteBuilder MapHunterEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/hunter").WithTags("Hunter").RequireRateLimiting("hunter");

        group.MapGet("/search", async (string? marketplace, string? q, int? limit, HunterService service,
            HttpContext context, CancellationToken ct) =>
        {
            context.Response.Headers.CacheControl = "no-store";
            return TypedResults.Ok(await service.Buscar(marketplace, q, limit, ct));
        });

        return app;
    }
}
