using SAMS.AI.Application;
using SAMS.AI.Application.Modules.Academic;
using SAMS.AI.Domain;

namespace SAMS.AI.Application.Tests;

public class AcademicServiceTests
{
    [Fact]
    public async Task Prerequisite_loop_is_rejected()
    {
        // Course 1 already requires course 2, so course 2 may not require course 1.
        var request = new CourseRequest("C2", "Course 2", 3, 30, 0, [new(1, PrerequisiteType.Prerequisite)]);
        var error = await Assert.ThrowsAsync<AppException>(() => new CourseService(new FakeCourses(), null!).SaveAsync(2, request, default));
        Assert.Equal(422, error.Status);
    }

    [Fact]
    public async Task Curriculum_with_too_few_credits_cannot_be_approved()
    {
        var service = new CurriculumService(new FakeCurricula(), new FakeCourses(), null!, null!, null!, null!);
        var error = await Assert.ThrowsAsync<AppException>(() => service.ApproveAsync(5, default));
        Assert.Equal(422, error.Status);
    }

    internal class FakeCourses : ICourseRepository
    {
        public Task<Course?> FindAsync(int id, CancellationToken ct) => Task.FromResult<Course?>(new Course { Id = id });
        public Task<bool> CodeExistsAsync(string code, int? exceptId, CancellationToken ct) => Task.FromResult(false);
        public Task<Dictionary<int, decimal>> GetCreditsAsync(IReadOnlyCollection<int> ids, CancellationToken ct) =>
            Task.FromResult(ids.ToDictionary(x => x, _ => 3m));
        public Task<List<PrerequisiteEdge>> GetEdgesAsync(CancellationToken ct) =>
            Task.FromResult(new List<PrerequisiteEdge> { new(1, 2, PrerequisiteType.Prerequisite) });

        public Task<(List<Course> Items, int Total)> SearchAsync(string? s, int p, int size, CancellationToken ct) => throw new NotSupportedException();
        public Task<Dictionary<int, List<PrerequisiteDto>>> GetPrerequisitesAsync(IReadOnlyCollection<int> ids, CancellationToken ct) => throw new NotSupportedException();
        public Task SetPrerequisitesAsync(int id, IReadOnlyCollection<PrerequisiteDto> items, CancellationToken ct) => throw new NotSupportedException();
        public Task<bool> IsUsedAsync(int id, CancellationToken ct) => throw new NotSupportedException();
        public void Add(Course course) => throw new NotSupportedException();
        public void Remove(Course course) => throw new NotSupportedException();
        public Task SaveAsync(CancellationToken ct) => throw new NotSupportedException();
    }

internal class FakeCurricula(CurriculumStatus status = CurriculumStatus.Draft) : ICurriculumRepository
    {
        public Task<Curriculum?> FindAsync(int id, CancellationToken ct) =>
            Task.FromResult<Curriculum?>(new Curriculum { Id = id, Status = status, RequiredCredits = 120, MajorId = 1, CohortId = 1 });
        public Task<Dictionary<int, List<CurriculumCourseDto>>> GetCoursesAsync(IReadOnlyCollection<int> ids, CancellationToken ct) =>
            Task.FromResult(ids.ToDictionary(x => x, _ => new List<CurriculumCourseDto> { new(1, true, null, null) }));

        public Task<(List<Curriculum> Items, int Total)> SearchAsync(int page, int size, CancellationToken ct) => throw new NotSupportedException();
        public Task<bool> ExistsAsync(int a, int b, int c, int d, int v, int? e, CancellationToken ct) => throw new NotSupportedException();
        public Task<int> NextVersionAsync(int a, int b, int c, int d, CancellationToken ct) => throw new NotSupportedException();
        public Task SetCoursesAsync(int id, IReadOnlyCollection<CurriculumCourseDto> items, CancellationToken ct) => throw new NotSupportedException();
        public void Add(Curriculum curriculum) => throw new NotSupportedException();
        public void Remove(Curriculum curriculum) => throw new NotSupportedException();
        public Task SaveAsync(CancellationToken ct) => throw new NotSupportedException();
    }
}
