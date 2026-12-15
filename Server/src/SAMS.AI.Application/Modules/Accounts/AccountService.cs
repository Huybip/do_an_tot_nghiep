using System.ComponentModel.DataAnnotations;
using SAMS.AI.Application.Modules.Catalogs;
using SAMS.AI.Domain;

namespace SAMS.AI.Application.Modules.Accounts;

public record RoleAssignment(int RoleId, int? DepartmentId);
public record UserDto(int Id, string UserName, string? Email, bool IsActive, List<RoleAssignment> Roles);
public record RoleDto(int Id, string Code, string Name, List<int> PermissionIds);
public record PermissionDto(int Id, string Code, string Name);

public record CreateUserRequest(
    [Required, MaxLength(50), RegularExpression(@"^[A-Za-z0-9._-]+$")] string UserName,
    [EmailAddress, MaxLength(254)] string? Email,
    [Required, MinLength(8), MaxLength(128)] string Password,
    [Required] List<RoleAssignment> Roles);
public record UpdateUserRequest([EmailAddress, MaxLength(254)] string? Email, bool IsActive, [Required] List<RoleAssignment> Roles);
public record ResetPasswordRequest([Required, MinLength(8), MaxLength(128)] string Password);
public record SetPermissionsRequest([Required] List<int> PermissionIds);

public interface IAccountRepository
{
    Task<(List<User> Items, int Total)> SearchAsync(string? search, int page, int pageSize, CancellationToken ct);
    Task<User?> FindAsync(int id, CancellationToken ct);
    Task<bool> UserNameExistsAsync(string userName, int? exceptId, CancellationToken ct);
    Task<bool> EmailExistsAsync(string email, int? exceptId, CancellationToken ct);
    void Add(User user);
    Task<Dictionary<int, List<RoleAssignment>>> GetAssignmentsAsync(IReadOnlyCollection<int> userIds, CancellationToken ct);
    Task SetAssignmentsAsync(int userId, IReadOnlyCollection<RoleAssignment> assignments, CancellationToken ct);
    Task<int> CountRolesAsync(IReadOnlyCollection<int> roleIds, CancellationToken ct);
    Task<List<RoleDto>> GetRolesAsync(CancellationToken ct);
    Task<Role?> GetRoleAsync(int id, CancellationToken ct);
    Task<List<PermissionDto>> GetPermissionsAsync(CancellationToken ct);
    Task SetRolePermissionsAsync(int roleId, IReadOnlyCollection<int> permissionIds, CancellationToken ct);
    Task SaveAsync(CancellationToken ct);
}

public class AccountService(IAccountRepository accounts, IUserRepository users, IPasswordService passwords,
    IRepository<Department> departments, ICurrentUser currentUser)
{
    public async Task<PagedResult<UserDto>> SearchAsync(string? search, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Clamp(page, 1, 100_000);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var (items, total) = await accounts.SearchAsync(search?.Trim(), page, pageSize, ct);
        var roles = await accounts.GetAssignmentsAsync(items.Select(x => x.Id).ToList(), ct);
        return new(items.Select(u => Map(u, roles.GetValueOrDefault(u.Id) ?? [])).ToList(), page, pageSize, total);
    }

    public async Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken ct)
    {
        var userName = request.UserName.Trim();
        var email = Normalize(request.Email);
        if (await accounts.UserNameExistsAsync(userName, null, ct)) throw new AppException(409, "Tên đăng nhập đã tồn tại.", "userName");
        if (email is not null && await accounts.EmailExistsAsync(email, null, ct)) throw new AppException(409, "Email đã được dùng.", "email");
        var roles = await CheckRolesAsync(request.Roles, ct);

        var user = new User { UserName = userName, Email = email };
        user.PasswordHash = passwords.Hash(user, request.Password);
        accounts.Add(user);
        await accounts.SaveAsync(ct);
        await accounts.SetAssignmentsAsync(user.Id, roles, ct);
        await accounts.SaveAsync(ct);
        return Map(user, roles);
    }

    public async Task<UserDto> UpdateAsync(int id, UpdateUserRequest request, CancellationToken ct)
    {
        var user = await accounts.FindAsync(id, ct) ?? throw new AppException(404, "Không tìm thấy tài khoản.");
        var email = Normalize(request.Email);
        if (email is not null && await accounts.EmailExistsAsync(email, id, ct)) throw new AppException(409, "Email đã được dùng.", "email");
        var roles = await CheckRolesAsync(request.Roles, ct);
        var before = (await accounts.GetAssignmentsAsync([id], ct)).GetValueOrDefault(id) ?? [];
        var rolesChanged = !before.ToHashSet().SetEquals(roles);

        // An admin who locks themselves out leaves nobody able to repair the system.
        if (id == currentUser.UserId && (!request.IsActive || rolesChanged))
            throw new AppException(422, "Không thể tự khóa hoặc tự đổi vai trò của chính mình.");

        user.Email = email;
        user.IsActive = request.IsActive;
        if (rolesChanged) await accounts.SetAssignmentsAsync(id, roles, ct);
        await accounts.SaveAsync(ct);
        if (!request.IsActive || rolesChanged) await users.RevokeAllAsync(id, ct);
        return Map(user, roles);
    }

    public async Task ResetPasswordAsync(int id, ResetPasswordRequest request, CancellationToken ct)
    {
        var user = await accounts.FindAsync(id, ct) ?? throw new AppException(404, "Không tìm thấy tài khoản.");
        user.PasswordHash = passwords.Hash(user, request.Password);
        await accounts.SaveAsync(ct);
        await users.RevokeAllAsync(id, ct);
    }

    public Task<List<RoleDto>> GetRolesAsync(CancellationToken ct) => accounts.GetRolesAsync(ct);
    public Task<List<PermissionDto>> GetPermissionsAsync(CancellationToken ct) => accounts.GetPermissionsAsync(ct);

    public async Task SetRolePermissionsAsync(int roleId, SetPermissionsRequest request, CancellationToken ct)
    {
        var role = await accounts.GetRoleAsync(roleId, ct) ?? throw new AppException(404, "Không tìm thấy vai trò.");
        if (role.Code == RoleCodes.Admin) throw new AppException(422, "Không sửa quyền của vai trò Admin.");
        var known = (await accounts.GetPermissionsAsync(ct)).Select(p => p.Id).ToHashSet();
        var ids = request.PermissionIds.Distinct().ToList();
        if (ids.Any(x => !known.Contains(x))) throw new AppException(422, "Có quyền không tồn tại.", "permissionIds");
        await accounts.SetRolePermissionsAsync(roleId, ids, ct);
        await accounts.SaveAsync(ct);
    }

    private async Task<List<RoleAssignment>> CheckRolesAsync(List<RoleAssignment> requested, CancellationToken ct)
    {
        var roles = requested.Distinct().ToList();
        if (roles.Count == 0) throw new AppException(422, "Cần ít nhất một vai trò.", "roles");
        var roleIds = roles.Select(x => x.RoleId).Distinct().ToList();
        if (await accounts.CountRolesAsync(roleIds, ct) != roleIds.Count) throw new AppException(422, "Có vai trò không tồn tại.", "roles");
        foreach (var departmentId in roles.Where(x => x.DepartmentId is not null).Select(x => x.DepartmentId!.Value).Distinct())
            if (await departments.FindAsync(departmentId, ct) is null) throw new AppException(422, "Có đơn vị không tồn tại.", "roles");
        return roles;
    }

    private static string? Normalize(string? email) => string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLowerInvariant();
    private static UserDto Map(User u, List<RoleAssignment> roles) => new(u.Id, u.UserName, u.Email, u.IsActive, roles);
}
