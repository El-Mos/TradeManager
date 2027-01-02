namespace TradeManager.Application.Models.Common;

public sealed record Result<T>(int StatusCode, T? Value = default, string? Error = null)
{
    public static Result<T> Ok(T value) => new(200, value);
    public static Result<T> Created(T value) => new(201, value);
    public static Result<T> NoContent() => new(204);
    public static Result<T> Invalid(string error) => new(400, default, error);
    public static Result<T> Forbidden(string error) => new(403, default, error);
    public static Result<T> NotFound(string error) => new(404, default, error);
    public static Result<T> Conflict(string error) => new(409, default, error);
}
