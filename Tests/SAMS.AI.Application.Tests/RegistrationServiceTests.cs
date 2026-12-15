using System.Linq.Expressions;
using SAMS.AI.Application;
using SAMS.AI.Application.Modules.Catalogs;
using SAMS.AI.Application.Modules.Registration;
using SAMS.AI.Domain;

namespace SAMS.AI.Application.Tests;

public class RegistrationServiceTests
{
    [Fact]
    public async Task New_period_uses_the_confirmed_default_credit_limits()
    {
        var repository = new FakeRegistrationRepository();
        var service = Service(repository);
        var request = new RegistrationPeriodRequest(1, 2, DateTime.UtcNow.AddHours(1), DateTime.UtcNow.AddHours(2));

        var period = await service.SavePeriodAsync(null, request, default);

        Assert.Equal(RegistrationDefaults.MinCredits, period.MinCredits);
        Assert.Equal(RegistrationDefaults.MaxCredits, period.MaxCredits);
    }

    [Fact]
    public async Task Registration_rejects_a_missing_prerequisite()
    {
        var repository = new FakeRegistrationRepository
        {
            Prerequisites = [new(10, 9, PrerequisiteType.Prerequisite)],
        };
        var service = Service(repository);

        var error = await Assert.ThrowsAsync<AppException>(() => service.RegisterAsync(100, default));

        Assert.Equal(422, error.Status);
        Assert.Contains("tiên quyết", error.Message);
    }

    [Fact]
    public async Task Registration_rejects_when_maximum_credits_is_exceeded()
    {
        var repository = new FakeRegistrationRepository
        {
            Existing = [new(50, 101, 11, "SEC-101", "C101", "Đã đăng ký", 24m, RegistrationStatus.Active, DateTime.UtcNow)],
        };
        var service = Service(repository);

        var error = await Assert.ThrowsAsync<AppException>(() => service.RegisterAsync(100, default));

        Assert.Equal(422, error.Status);
        Assert.Contains("tín chỉ", error.Message);
    }

    private static RegistrationService Service(FakeRegistrationRepository repository) =>
        new(repository, new FakeCatalogRepository<Semester>(), new FakeCatalogRepository<TrainingType>(), new FakeCurrentUser());

    private sealed class FakeCurrentUser : ICurrentUser
    {
        public int? UserId => 7;
    }

    private sealed class FakeCatalogRepository<T> : IRepository<T> where T : CodedEntity, new()
    {
        public Task<T?> FindAsync(int id, CancellationToken ct) => Task.FromResult<T?>(new T { Id = id });
        public Task<(List<T> Items, int Total)> SearchAsync(string? search, int page, int pageSize, CancellationToken ct) => throw new NotSupportedException();
        public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct) => Task.FromResult(false);
        public Task<bool> IsReferencedAsync(int id, CancellationToken ct) => Task.FromResult(false);
        public void Add(T entity) { }
        public void Remove(T entity) { }
        public Task SaveAsync(CancellationToken ct) => Task.CompletedTask;
    }

    private sealed class FakeRegistrationRepository : IRegistrationRepository
    {
        public List<RegistrationPrerequisite> Prerequisites { get; init; } = [];
        public List<RegisteredCourseData> Existing { get; init; } = [];
        private readonly RegistrationPeriod period = new()
        {
            Id = 1, SemesterId = 1, TrainingTypeId = 2,
            OpenAt = DateTime.UtcNow.AddHours(-1), CloseAt = DateTime.UtcNow.AddHours(1),
            MinCredits = 14, MaxCredits = 25,
        };

        public Task<(List<RegistrationPeriod> Items, int Total)> SearchPeriodsAsync(int? semesterId, int page, int pageSize, CancellationToken ct) => throw new NotSupportedException();
        public Task<RegistrationPeriod?> FindPeriodAsync(int id, CancellationToken ct) => Task.FromResult<RegistrationPeriod?>(period);
        public Task<bool> PeriodExistsAsync(int semesterId, int trainingTypeId, int? exceptId, CancellationToken ct) => Task.FromResult(false);
        public Task<bool> PeriodHasRegistrationsAsync(int periodId, CancellationToken ct) => Task.FromResult(false);
        public void AddPeriod(RegistrationPeriod period) => period.Id = 2;
        public void RemovePeriod(RegistrationPeriod period) { }
        public Task<RegistrationStudent?> FindStudentByUserIdAsync(int userId, CancellationToken ct) =>
            Task.FromResult<RegistrationStudent?>(new(5, 20, 2, StudentStatus.Studying));
        public Task<RegistrationPeriod?> FindOpenPeriodAsync(int trainingTypeId, DateTime at, CancellationToken ct) => Task.FromResult<RegistrationPeriod?>(period);
        public Task<List<RegistrationSectionData>> GetOpenSectionsAsync(int periodId, int curriculumId, CancellationToken ct) =>
            Task.FromResult(new List<RegistrationSectionData> { new(100, "SEC-100", 10, "C010", "Học phần kiểm thử", 2m, 40, 1) });
        public Task<List<RegistrationPrerequisite>> GetPrerequisitesAsync(IReadOnlyCollection<int> courseIds, CancellationToken ct) => Task.FromResult(Prerequisites);
        public Task<HashSet<int>> GetPassedCourseIdsAsync(int studentId, CancellationToken ct) => Task.FromResult(new HashSet<int>());
        public Task<List<RegisteredCourseData>> GetRegistrationsAsync(int studentId, int periodId, CancellationToken ct) => Task.FromResult(Existing);
        public Task<List<RegistrationSchedule>> GetPublishedSchedulesAsync(int semesterId, CancellationToken ct) => Task.FromResult(new List<RegistrationSchedule>());
        public Task<CourseRegistration?> FindActiveRegistrationAsync(int id, int studentId, CancellationToken ct) => Task.FromResult<CourseRegistration?>(null);
        public Task<bool> TryReserveSeatAsync(int sectionId, CancellationToken ct) => Task.FromResult(true);
        public Task<bool> TryReleaseSeatAsync(int sectionId, CancellationToken ct) => Task.FromResult(true);
        public void AddRegistration(CourseRegistration registration) => registration.Id = 123;
        public Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken ct) => action();
        public Task SaveAsync(CancellationToken ct) => Task.CompletedTask;
    }
}
