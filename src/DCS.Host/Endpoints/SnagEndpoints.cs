using DCS.Application.Abstractions;
using DCS.Application.Features.CreateSnag;
using DCS.Application.Features.GetSnags;
using DCS.Domain.Enumerations;

namespace DCS.Host.Endpoints;

public static class SnagEndpoints
{
    /// <summary>Body for nominating a snag. The acting role may also be supplied via the X-Role header.</summary>
    public sealed record CreateSnagRequest(SnagClass? Class, string? Description, string? ActingRoleCode);

    public static void MapSnagEndpoints(this IEndpointRouteBuilder app)
    {
        // Existing snags — backs the duplicate-confirmation display before a new nomination.
        app.MapGet("/workflows/{code}/snags", async (string code, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetSnagsQuery(code), ct);
            return result.ToHttp();
        });

        // Nominate a snag (CTL only — enforced in the handler).
        app.MapPost("/workflows/{code}/snags", async (
            string code,
            CreateSnagRequest body,
            HttpRequest http,
            ISender sender,
            CancellationToken ct) =>
        {
            var actingRole = http.Headers["X-Role"].FirstOrDefault()
                ?? body.ActingRoleCode
                ?? string.Empty;

            var command = new CreateSnagCommand(actingRole, body.Class, body.Description, code);
            var result = await sender.Send(command, ct);
            return result.ToHttp();
        });
    }
}
