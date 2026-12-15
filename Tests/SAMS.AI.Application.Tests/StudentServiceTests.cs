using System.Linq.Expressions;
using SAMS.AI.Application;
using SAMS.AI.Application.Modules.Catalogs;
using SAMS.AI.Application.Modules.People;
using SAMS.AI.Domain;

namespace SAMS.AI.Application.Tests;

public class StudentServiceTests
{
    private static readonly StudentRequest Request = new("SV001", "Test Student", new DateOnly(2005, 1, 1), null, null, 5, 9, 1, StudentStatus.Studying);

    private static StudentService Service(CurriculumStatus status) => new(new FakeStudents(), new AcademicServiceTests.FakeCurricula(status),
        new FakeRepository<Major>(id => new Major { Id = id }), new FakeRepository<AdministrativeClass>(id => new AdministrativeClass { Id = id, MajorId = 99, CohortId = 1 }),
        new FakeRepository<DeliveryMode>(id => new DeliveryMode { Id = id }));

    [Fact]
    public async Task Student_needs_an_approved_curriculum()
    {
        var error = await Assert.ThrowsAsync<AppException>(() => Service(CurriculumStatus.Draft).SaveAsync(null, Request, default));
        Assert.Equal(422, error.Status);
    }

    [Fact]
    public async Task Class_must_match_the_curriculum_major()
    {
        var error = await Assert.ThrowsAsync<AppException>(() => Service(CurriculumStatus.Approved).SaveAsync(null, Request, default));
        Assert.Equal(422, error.Status);
    }

    private class FakeStudents : IStudentRepository
    {
        public Task<bool> CodeExistsAsync(string code, int? exceptId, CancellationToken ct) => Task.FromResult(false);
        public Task<(List<Student> Items, int Total)> SearchAsync(string? s, StudentStatus? st, int? c, int p, int size, CancellationToken ct) => throw new NotSupportedException();
        public Task<Student?> FindAsync(int id, CancellationToken ct) => throw new NotSupportedException();
        public void Add(Student student) => throw new NotSupportedException();
        public void Remove(Student student) => throw new NotSupportedException();
        public Task SaveAsync(CancellationToken ct) => throw new NotSupportedException();
    }

    private class FakeRepository<T>(Func<int, T?> find) : IRepository<T> where T : CodedEntity
    {
        public Task<T?> FindAsync(int id, CancellationToken ct) => Task.FromResult(find(id));
        public Task<(List<T> Items, int Total)> SearchAsync(string? s, int p, int size, CancellationToken ct) => throw new NotSupportedException();
        public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct) => throw new NotSupportedException();
        public Task<bool> IsReferencedAsync(int id, CancellationToken ct) => throw new NotSupportedException();
        public void Add(T entity) => throw new NotSupportedException();
        public void Remove(T entity) => throw new NotSupportedException();
        public Task SaveAsync(CancellationToken ct) => throw new NotSupportedException();
    }
}
