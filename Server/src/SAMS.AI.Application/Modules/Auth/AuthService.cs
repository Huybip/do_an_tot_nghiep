using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using SAMS.AI.Domain;

namespace SAMS.AI.Application.Modules.Auth;

public record LoginRequest([Required, MaxLength(50)] string UserName, [Required, MaxLength(128)] string Password);
public record RefreshRequest([Required, MaxLength(200)] string RefreshToken);
public record TokenResponse(string AccessToken, DateTime ExpiresAt, string RefreshToken);

public class AuthService(IUserRepository users, IPasswordService passwords, ITokenService tokens)
{
    private static readonly TimeSpan RefreshLifetime = TimeSpan.FromDays(7);

    public async Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var user = await users.FindByNameAsync(request.UserName, ct);
        // Same message for unknown user and wrong password, so accounts cannot be enumerated.
        if (user is null || !user.IsActive || !passwords.Verify(user, request.Password))
            throw new AppException(401, "Sai tên đăng nhập hoặc mật khẩu.");
        return await IssueAsync(user, ct);
    }

    public async Task<TokenResponse> RefreshAsync(RefreshRequest request, CancellationToken ct)
    {
        var token = await users.FindTokenAsync(Hash(request.RefreshToken), ct) ?? throw Expired();
        if (!await users.TryRevokeAsync(token.Id, ct))
        {
            // A used token came back: treat it as stolen and end every session.
            await users.RevokeAllAsync(token.UserId, ct);
            throw Expired();
        }
        var user = await users.FindByIdAsync(token.UserId, ct);
        if (token.ExpiresAt <= DateTime.UtcNow || user is null || !user.IsActive) throw Expired();
        return await IssueAsync(user, ct);
    }

    public async Task LogoutAsync(RefreshRequest request, CancellationToken ct)
    {
        var token = await users.FindTokenAsync(Hash(request.RefreshToken), ct);
        if (token is not null) await users.TryRevokeAsync(token.Id, ct);
    }

    private async Task<TokenResponse> IssueAsync(User user, CancellationToken ct)
    {
        var access = tokens.Create(user, await users.GetPermissionsAsync(user.Id, ct));
        var refresh = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        await users.AddTokenAsync(new RefreshToken
        {
            UserId = user.Id, TokenHash = Hash(refresh), ExpiresAt = DateTime.UtcNow + RefreshLifetime
        }, ct);
        return new TokenResponse(access.Token, access.ExpiresAt, refresh);
    }

    private static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    private static AppException Expired() => new(401, "Phiên đăng nhập không còn hợp lệ.");
}
