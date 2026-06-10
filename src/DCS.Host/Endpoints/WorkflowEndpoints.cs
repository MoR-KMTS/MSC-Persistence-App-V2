using DCS.Application.Abstractions;
using DCS.Application.Features.CreateWorkflowDefinition;
using DCS.Application.Features.GetWorkflowDefinitionByCode;

namespace DCS.Host.Endpoints;

public static class WorkflowEndpoints
{
    public static void MapWorkflowEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

        // Keyed by {code} because the engine is generic — MSC is one of ~25 workflows.
        app.MapGet("/workflows/{code}", async (string code, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetWorkflowDefinitionByCodeQuery(code), ct);
            return result.ToHttp();
        });

        app.MapPost("/workflows", async (CreateWorkflowDefinitionCommand command, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(command, ct);
            return result.ToHttp();
        });
    }
}
