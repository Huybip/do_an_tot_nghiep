using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SAMS.AI.Application.Modules.Auth;

namespace SAMS.AI.API.Controllers;

[ApiController, Route("api/v1/auth"), EnableRateLimiting("auth")]
public class AuthController(AuthService auth) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ApiResponse> Login(LoginRequest request, CancellationToken ct) =>
        ApiResponse.Ok(await auth.LoginAsync(request, ct));

    [HttpPost("refresh")]
    public async Task<ApiResponse> Refresh(RefreshRequest request, CancellationToken ct) =>
        ApiResponse.Ok(await auth.RefreshAsync(request, ct));

    [HttpPost("logout")]
    public async Task<ApiResponse> Logout(RefreshRequest request, CancellationToken ct)
    {
        await auth.LogoutAsync(request, ct);
        return ApiResponse.Ok();
    }
}
