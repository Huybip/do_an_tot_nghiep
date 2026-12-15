using System.Linq.Expressions;
using SAMS.AI.Application;
using SAMS.AI.Application.Modules.Catalogs;
using SAMS.AI.Domain;

namespace SAMS.AI.Application.Tests;

public class SemesterServiceTests
{
    [Fact]
    public async Task End_date_must_be_after_start_date()
    {
        var day = new DateOnly(2027, 1, 1);
        var service = new SemesterService(new EmptyRepository());
        var error = await Assert.ThrowsAsync<AppException>(
            () => service.SaveAsync(null, new("HK1", "Học kỳ 1", "2026-2027", day, day), default));
        Assert.Equal(422, error.Status);
    }

    private class EmptyRepository : IRepository<Semester>
    {
        public Task<(List<Semester> Items, int Total)> SearchAsync(string? s, int p, int size, CancellationToken ct) =>
            Task.FromResult((new List<Semester>(), 0));
        public Task<Semester?> FindAsync(int id, CancellationToken ct) => Task.FromResult<Semester?>(null);
        public Task<bool> AnyAsync(Expression<Func<Semester, bool>> p, CancellationToken ct) => Task.FromResult(false);
        public Task<bool> IsReferencedAsync(int id, CancellationToken ct) => Task.FromResult(false);
        public void Add(Semester e) { }
        public void Remove(Semester e) { }
        public Task SaveAsync(CancellationToken ct) => Task.CompletedTask;
    }
}
