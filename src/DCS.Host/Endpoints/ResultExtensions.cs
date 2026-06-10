using DCS.Domain.Common;

namespace DCS.Host.Endpoints;

/// <summary>Translates a domain <see cref="Result{T}"/> into an HTTP response.</summary>
public static class ResultExtensions
{
    public static IResult ToHttp<T>(this Result<T> result)
    {
        if (result.IsSuccess)
            return Results.Ok(result.Value);

        var payload = new { error = result.Error.Code, message = result.Error.Message };
        return result.Error.Code switch
        {
            "NotFound" => Results.NotFound(payload),
            "Forbidden" => Results.Json(payload, statusCode: StatusCodes.Status403Forbidden),
            "Conflict" => Results.Conflict(payload),
            _ => Results.BadRequest(payload)
        };
    }
}
