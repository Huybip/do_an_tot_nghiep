using SAMS.AI.Application;

namespace SAMS.AI.API;

public record ApiError(string? Field, string Message);

public record ApiResponse(bool Success, string Message, object? Data, ApiError[]? Errors)
{
    public static ApiResponse Ok(object? data = null) => new(true, "OK", data, null);
    public static ApiResponse Fail(string message, params ApiError[] errors) => new(false, message, null, errors);
}

public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public int? UserId => int.TryParse(accessor.HttpContext?.User.FindFirst("sub")?.Value, out var id) ? id : null;
}
