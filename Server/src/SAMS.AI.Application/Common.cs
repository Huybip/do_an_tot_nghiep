using SAMS.AI.Domain;

namespace SAMS.AI.Application;

public class AppException(int status, string message, string? field = null) : Exception(message)
{
    public int Status { get; } = status;
    public string? Field { get; } = field;
}

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int Total);

public interface ICurrentUser { int? UserId { get; } }
public interface IPasswordService { string Hash(User user, string password); bool Verify(User user, string password); }
public interface ITokenService { (string Token, DateTime ExpiresAt) Create(User user, IEnumerable<string> permissions); }

public interface IUserRepository
{
    Task<User?> FindByNameAsync(string userName, CancellationToken ct);
    Task<User?> FindByIdAsync(int id, CancellationToken ct);
    Task<List<string>> GetPermissionsAsync(int userId, CancellationToken ct);
    Task<RefreshToken?> FindTokenAsync(string hash, CancellationToken ct);
    Task AddTokenAsync(RefreshToken token, CancellationToken ct);
    /// <summary>Returns false when the token was already revoked.</summary>
    Task<bool> TryRevokeAsync(int tokenId, CancellationToken ct);
    Task RevokeAllAsync(int userId, CancellationToken ct);
}

public interface IDepartmentRepository
{
    Task<(List<Department> Items, int Total)> SearchAsync(string? search, int page, int pageSize, CancellationToken ct);
    Task<Department?> FindAsync(int id, CancellationToken ct);
    Task<bool> CodeExistsAsync(string code, int? exceptId, CancellationToken ct);
    Task<bool> HasChildrenAsync(int id, CancellationToken ct);
    void Add(Department department);
    void Remove(Department department);
    Task SaveAsync(CancellationToken ct);
}
