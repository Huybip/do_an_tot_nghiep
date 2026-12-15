using SAMS.AI.Application;
using SAMS.AI.Application.Modules.Accounts;
using SAMS.AI.Domain;

namespace SAMS.AI.Application.Tests;

public class AccountServiceTests
{
    private static readonly List<RoleAssignment> AdminRole = [new(1, null)];

    private static AccountService Service(IAccountRepository repository) =>
        new(repository, null!, null!, null!, new CurrentUser(7));

    [Fact]
    public async Task Admin_cannot_deactivate_own_account()
    {
        var error = await Assert.ThrowsAsync<AppException>(
            () => Service(new FakeAccounts()).UpdateAsync(7, new(null, false, AdminRole), default));
        Assert.Equal(422, error.Status);
    }

    [Fact]
    public async Task Admin_role_permissions_are_locked()
    {
        var error = await Assert.ThrowsAsync<AppException>(
            () => Service(new FakeAccounts()).SetRolePermissionsAsync(1, new([1]), default));
        Assert.Equal(422, error.Status);
    }

    private class CurrentUser(int id) : ICurrentUser { public int? UserId { get; } = id; }

    private class FakeAccounts : IAccountRepository
    {
        public Task<User?> FindAsync(int id, CancellationToken ct) => Task.FromResult<User?>(new User { Id = id, UserName = "admin" });
        public Task<Role?> GetRoleAsync(int id, CancellationToken ct) => Task.FromResult<Role?>(new Role { Id = id, Code = RoleCodes.Admin });
        public Task<int> CountRolesAsync(IReadOnlyCollection<int> ids, CancellationToken ct) => Task.FromResult(ids.Count);
        public Task<Dictionary<int, List<RoleAssignment>>> GetAssignmentsAsync(IReadOnlyCollection<int> ids, CancellationToken ct) =>
            Task.FromResult(ids.ToDictionary(x => x, _ => AdminRole));
        public Task<bool> EmailExistsAsync(string email, int? exceptId, CancellationToken ct) => Task.FromResult(false);

        public Task<(List<User> Items, int Total)> SearchAsync(string? s, int p, int size, CancellationToken ct) => throw new NotSupportedException();
        public Task<bool> UserNameExistsAsync(string n, int? e, CancellationToken ct) => throw new NotSupportedException();
        public void Add(User user) => throw new NotSupportedException();
        public Task SetAssignmentsAsync(int id, IReadOnlyCollection<RoleAssignment> a, CancellationToken ct) => throw new NotSupportedException();
        public Task<List<RoleDto>> GetRolesAsync(CancellationToken ct) => throw new NotSupportedException();
        public Task<List<PermissionDto>> GetPermissionsAsync(CancellationToken ct) => throw new NotSupportedException();
        public Task SetRolePermissionsAsync(int id, IReadOnlyCollection<int> ids, CancellationToken ct) => throw new NotSupportedException();
        public Task SaveAsync(CancellationToken ct) => throw new NotSupportedException();
    }
}
