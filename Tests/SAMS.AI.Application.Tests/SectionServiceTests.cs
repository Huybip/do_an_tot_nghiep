using SAMS.AI.Application;
using SAMS.AI.Application.Modules.Planning;
using SAMS.AI.Domain;

namespace SAMS.AI.Application.Tests;

public class SectionServiceTests
{
    private static SectionService Service(SectionStatus status, int registered) =>
        new(new FakeSections(status, registered), null!, null!, null!);

    [Fact]
    public async Task Section_with_registrations_cannot_be_cancelled()
    {
        var error = await Assert.ThrowsAsync<AppException>(
            () => Service(SectionStatus.Open, 5).SetStatusAsync(1, new(SectionStatus.Cancelled, "No lecturer"), default));
        Assert.Equal(422, error.Status);
    }

    [Fact]
    public async Task Planned_section_cannot_jump_to_closed()
    {
        var error = await Assert.ThrowsAsync<AppException>(
            () => Service(SectionStatus.Planned, 0).SetStatusAsync(1, new(SectionStatus.Closed, null), default));
        Assert.Equal(422, error.Status);
    }

    [Fact]
    public async Task Cancelling_needs_a_reason()
    {
        var error = await Assert.ThrowsAsync<AppException>(
            () => Service(SectionStatus.Open, 0).SetStatusAsync(1, new(SectionStatus.Cancelled, " "), default));
        Assert.Equal(422, error.Status);
    }

    private class FakeSections(SectionStatus status, int registered) : ISectionRepository
    {
        public Task<CourseSection?> FindAsync(int id, CancellationToken ct) =>
            Task.FromResult<CourseSection?>(new CourseSection { Id = id, Status = status, RegisteredCount = registered, MaxStudents = 40 });
        public Task<Dictionary<int, string>> GetLecturerNamesAsync(IReadOnlyCollection<int> ids, CancellationToken ct) => Task.FromResult(new Dictionary<int, string>());
        public Task SaveAsync(CancellationToken ct) => Task.CompletedTask;

        public Task<(List<CourseSection> Items, int Total)> SearchAsync(string? s, int? sem, SectionStatus? st, int p, int size, CancellationToken ct) => throw new NotSupportedException();
        public Task<bool> CodeExistsAsync(int semesterId, string code, int? exceptId, CancellationToken ct) => throw new NotSupportedException();
        public Task<bool> IsScheduledAsync(int sectionId, CancellationToken ct) => throw new NotSupportedException();
        public void Add(CourseSection section) => throw new NotSupportedException();
        public void Remove(CourseSection section) => throw new NotSupportedException();
    }
}
