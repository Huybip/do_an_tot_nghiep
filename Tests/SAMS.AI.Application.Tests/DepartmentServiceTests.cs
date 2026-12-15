using SAMS.AI.Application;
using SAMS.AI.Application.Modules.Organization;
using SAMS.AI.Domain;

namespace SAMS.AI.Application.Tests;

public class DepartmentServiceTests
{
    private readonly FakeRepository _repository = new(
        new Department { Id = 1, Code = "CNTT", Name = "Khoa CNTT" },
        new Department { Id = 2, Code = "KTPM", Name = "Bộ môn KTPM", ParentId = 1 });

    private DepartmentService Service => new(_repository);

    private async Task<int> StatusOf(Func<Task> action) => (await Assert.ThrowsAsync<AppException>(action)).Status;

    [Fact]
    public async Task Duplicate_code_is_rejected_ignoring_case() =>
        Assert.Equal(409, await StatusOf(() => Service.CreateAsync(new("cntt", "X", DepartmentType.Faculty, null), default)));

    [Fact]
    public async Task Parent_cycle_is_rejected() =>
        Assert.Equal(422, await StatusOf(() => Service.UpdateAsync(1, new("CNTT", "X", DepartmentType.Faculty, 2), default)));

    [Fact]
    public async Task Unit_with_children_cannot_be_deleted() =>
        Assert.Equal(422, await StatusOf(() => Service.DeleteAsync(1, default)));

    private class FakeRepository(params Department[] seed) : IDepartmentRepository
    {
        private readonly List<Department> _items = [.. seed];
        public Task<(List<Department> Items, int Total)> SearchAsync(string? s, int p, int size, CancellationToken ct) =>
            Task.FromResult((_items, _items.Count));
        public Task<Department?> FindAsync(int id, CancellationToken ct) => Task.FromResult(_items.Find(x => x.Id == id));
        public Task<bool> CodeExistsAsync(string code, int? except, CancellationToken ct) =>
            Task.FromResult(_items.Exists(x => x.Code == code && x.Id != except));
        public Task<bool> HasChildrenAsync(int id, CancellationToken ct) => Task.FromResult(_items.Exists(x => x.ParentId == id));
        public void Add(Department d) => _items.Add(d);
        public void Remove(Department d) => _items.Remove(d);
        public Task SaveAsync(CancellationToken ct) => Task.CompletedTask;
    }
}
