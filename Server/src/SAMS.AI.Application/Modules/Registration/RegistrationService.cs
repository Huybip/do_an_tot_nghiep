using System.ComponentModel.DataAnnotations;
using SAMS.AI.Application.Modules.Catalogs;
using SAMS.AI.Domain;

namespace SAMS.AI.Application.Modules.Registration;

public static class RegistrationDefaults
{
    public const decimal MinCredits = 14m;
    public const decimal MaxCredits = 25m;
}

public record RegistrationPeriodRequest(
    [Range(1, int.MaxValue)] int SemesterId,
    [Range(1, int.MaxValue)] int TrainingTypeId,
    DateTime OpenAt,
    DateTime CloseAt,
    [Range(0, 999)] decimal? MinCredits = RegistrationDefaults.MinCredits,
    [Range(0.1, 999)] decimal? MaxCredits = RegistrationDefaults.MaxCredits);

public record RegistrationPeriodDto(int Id, int SemesterId, int TrainingTypeId, DateTime OpenAt, DateTime CloseAt,
    decimal? MinCredits, decimal? MaxCredits, int OpenSectionCount = 0);

public record OpenPeriodOptionDto(int Id, int SemesterId, string SemesterCode, string SemesterName, string AcademicYear,
    DateTime OpenAt, DateTime CloseAt, decimal? MinCredits, decimal? MaxCredits);

public record RegistrationSectionDto(int Id, string Code, int CourseId, string CourseCode, string CourseName,
    decimal Credits, int MaxStudents, int RegisteredCount, bool PrerequisitesMet, bool HasScheduleConflict,
    string? BlockReason);

public record CourseRegistrationDto(int Id, int CourseSectionId, string SectionCode, int CourseId, string CourseCode,
    string CourseName, decimal Credits, RegistrationStatus Status, DateTime RegisteredAt);

public record RegistrationSectionDetailDto(int Id, string Code, int CourseId, string CourseCode, string CourseName,
    decimal Credits, int MaxStudents, int RegisteredCount, bool PrerequisitesMet, bool HasScheduleConflict,
    string? BlockReason, string? LecturerName, string? ScheduleSummary);

public record CourseRegistrationDetailDto(int Id, int CourseSectionId, string SectionCode, int CourseId, string CourseCode,
    string CourseName, decimal Credits, RegistrationStatus Status, DateTime RegisteredAt, string? LecturerName, string? ScheduleSummary);

public record MyRegistrationContextDto(string StudentCode, string FullName, string TrainingTypeName,
    OpenPeriodOptionDto? Period, List<OpenPeriodOptionDto> OpenPeriods, decimal CurrentCredits,
    List<RegistrationSectionDetailDto> AvailableSections, List<CourseRegistrationDetailDto> Registrations);

public record StaffRegistrationDto(int Id, int StudentId, string StudentCode, string StudentName, int CourseSectionId,
    string SectionCode, int CourseId, string CourseCode, string CourseName, decimal Credits, int RegistrationPeriodId,
    int SemesterId, RegistrationStatus Status, DateTime RegisteredAt, decimal? TotalScore, bool IsPassed, DateTime? ResultPublishedAt);

public record SectionRegistrationStatDto(int CourseSectionId, string SectionCode, string CourseCode, string CourseName,
    decimal Credits, int RegisteredCount, int MaxStudents, SectionStatus Status);

public record RegistrationStatisticsDto(RegistrationPeriodDto Period, int TotalActiveRegistrations, int TotalCancelledRegistrations,
    int DistinctStudents, int BelowMinCreditsStudents, int FullSectionsCount, List<SectionRegistrationStatDto> Sections);

public record SectionResultDto(int CourseRegistrationId, int StudentId, string StudentCode, string FullName,
    decimal? TotalScore, bool IsPassed, DateTime? PublishedAt);

public record SectionResultItemRequest([Range(1, int.MaxValue)] int CourseRegistrationId,
    [Range(0, 10)] decimal? TotalScore, bool IsPassed);

public record SaveSectionResultsRequest([Required] List<SectionResultItemRequest> Items);

public record RegistrationStudent(int StudentId, int CurriculumId, int TrainingTypeId, StudentStatus Status,
    string StudentCode = "", string FullName = "", string TrainingTypeName = "");
public record RegistrationSectionData(int Id, string Code, int CourseId, string CourseCode, string CourseName,
    decimal Credits, int MaxStudents, int RegisteredCount, string? LecturerName = null);
public record RegistrationPrerequisite(int CourseId, int RequiredCourseId, PrerequisiteType Type);
public record RegisteredCourseData(int Id, int CourseSectionId, int CourseId, string SectionCode, string CourseCode,
    string CourseName, decimal Credits, RegistrationStatus Status, DateTime RegisteredAt, string? LecturerName = null);
public record RegistrationSchedule(int CourseSectionId, int DayOfWeek, int StartPeriod, int PeriodCount, int StartWeek, int EndWeek);

public interface IRegistrationRepository
{
    Task<(List<RegistrationPeriod> Items, int Total)> SearchPeriodsAsync(int? semesterId, int page, int pageSize, CancellationToken ct);
    Task<RegistrationPeriod?> FindPeriodAsync(int id, CancellationToken ct);
    Task<bool> PeriodExistsAsync(int semesterId, int trainingTypeId, int? exceptId, CancellationToken ct);
    Task<bool> PeriodHasRegistrationsAsync(int periodId, CancellationToken ct);
    void AddPeriod(RegistrationPeriod period);
    void RemovePeriod(RegistrationPeriod period);

    Task<RegistrationStudent?> FindStudentByUserIdAsync(int userId, CancellationToken ct);
    Task<RegistrationPeriod?> FindOpenPeriodAsync(int trainingTypeId, DateTime at, CancellationToken ct);
    Task<List<OpenPeriodOptionDto>> FindOpenPeriodsAsync(int trainingTypeId, DateTime at, CancellationToken ct);
    Task<Dictionary<int, int>> CountOpenSectionsBySemesterAsync(IReadOnlyCollection<int> semesterIds, CancellationToken ct);
    Task<List<RegistrationSectionData>> GetOpenSectionsAsync(int periodId, int curriculumId, CancellationToken ct);
    Task<List<RegistrationPrerequisite>> GetPrerequisitesAsync(IReadOnlyCollection<int> courseIds, CancellationToken ct);
    Task<HashSet<int>> GetPassedCourseIdsAsync(int studentId, CancellationToken ct);
    Task<List<RegisteredCourseData>> GetRegistrationsAsync(int studentId, int periodId, CancellationToken ct);
    Task<List<RegistrationSchedule>> GetPublishedSchedulesAsync(int semesterId, CancellationToken ct);
    Task<CourseRegistration?> FindActiveRegistrationAsync(int id, int studentId, CancellationToken ct);
    Task<bool> TryReserveSeatAsync(int sectionId, CancellationToken ct);
    Task<bool> TryReleaseSeatAsync(int sectionId, CancellationToken ct);
    void AddRegistration(CourseRegistration registration);

    Task<(List<StaffRegistrationDto> Items, int Total)> SearchStaffRegistrationsAsync(int? semesterId, int? periodId,
        int? sectionId, RegistrationStatus? status, string? search, int page, int pageSize, CancellationToken ct);
    Task<RegistrationStatisticsDto> GetPeriodStatisticsAsync(RegistrationPeriod period, CancellationToken ct);
    Task<bool> SectionExistsAsync(int sectionId, CancellationToken ct);
    Task<List<SectionResultDto>> GetSectionResultsAsync(int sectionId, CancellationToken ct);
    Task<List<CourseRegistration>> GetActiveSectionRegistrationsAsync(int sectionId, CancellationToken ct);
    Task<List<CourseResult>> GetCourseResultsByRegistrationIdsAsync(IReadOnlyCollection<int> registrationIds, CancellationToken ct);
    void AddCourseResult(CourseResult result);

    Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken ct);
    Task SaveAsync(CancellationToken ct);
}

public class RegistrationService(IRegistrationRepository registrations, IRepository<Semester> semesters,
    IRepository<TrainingType> trainingTypes, ICurrentUser currentUser)
{
    public async Task<PagedResult<RegistrationPeriodDto>> SearchPeriodsAsync(int? semesterId, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Clamp(page, 1, 100_000);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var (items, total) = await registrations.SearchPeriodsAsync(semesterId, page, pageSize, ct);
        var openCounts = items.Count == 0
            ? new Dictionary<int, int>()
            : await registrations.CountOpenSectionsBySemesterAsync(items.Select(x => x.SemesterId).Distinct().ToList(), ct);
        return new(items.Select(p => Map(p, openCounts.GetValueOrDefault(p.SemesterId))).ToList(), page, pageSize, total);
    }

    public async Task<RegistrationPeriodDto> SavePeriodAsync(int? id, RegistrationPeriodRequest request, CancellationToken ct)
    {
        var openAt = DateTime.SpecifyKind(request.OpenAt, DateTimeKind.Utc);
        var closeAt = DateTime.SpecifyKind(request.CloseAt, DateTimeKind.Utc);
        if (openAt >= closeAt) throw new AppException(422, "Thời điểm mở phải trước thời điểm đóng.", "openAt");
        if (request.MinCredits is not null && request.MaxCredits is not null && request.MinCredits > request.MaxCredits)
            throw new AppException(422, "Tín chỉ tối thiểu không được lớn hơn tối đa.", "minCredits");
        if (await semesters.FindAsync(request.SemesterId, ct) is null)
            throw new AppException(422, "Không tìm thấy học kỳ.", "semesterId");
        if (await trainingTypes.FindAsync(request.TrainingTypeId, ct) is null)
            throw new AppException(422, "Không tìm thấy loại hình đào tạo.", "trainingTypeId");
        if (await registrations.PeriodExistsAsync(request.SemesterId, request.TrainingTypeId, id, ct))
            throw new AppException(409, "Học kỳ và loại hình đào tạo đã có đợt đăng ký.");

        RegistrationPeriod period;
        if (id is int existing)
        {
            period = await registrations.FindPeriodAsync(existing, ct) ?? throw new AppException(404, "Không tìm thấy đợt đăng ký.");
            if (await registrations.PeriodHasRegistrationsAsync(existing, ct))
                throw new AppException(422, "Đợt đăng ký đã có dữ liệu, không thể sửa cấu hình.");
        }
        else
        {
            period = new RegistrationPeriod();
            registrations.AddPeriod(period);
        }

        period.SemesterId = request.SemesterId;
        period.TrainingTypeId = request.TrainingTypeId;
        period.OpenAt = openAt;
        period.CloseAt = closeAt;
        period.MinCredits = request.MinCredits;
        period.MaxCredits = request.MaxCredits;
        await registrations.SaveAsync(ct);
        return Map(period);
    }

    public async Task DeletePeriodAsync(int id, CancellationToken ct)
    {
        var period = await registrations.FindPeriodAsync(id, ct) ?? throw new AppException(404, "Không tìm thấy đợt đăng ký.");
        if (await registrations.PeriodHasRegistrationsAsync(id, ct))
            throw new AppException(422, "Đợt đăng ký đã có dữ liệu, không thể xóa.");
        registrations.RemovePeriod(period);
        await registrations.SaveAsync(ct);
    }

    public async Task<MyRegistrationContextDto> GetMyContextAsync(int? periodId, CancellationToken ct)
    {
        var student = await RequireStudentAsync(ct);
        var openPeriods = await registrations.FindOpenPeriodsAsync(student.TrainingTypeId, DateTime.UtcNow, ct);
        if (openPeriods.Count == 0)
            return new(student.StudentCode, student.FullName, student.TrainingTypeName, null, [], 0m, [], []);

        var period = (periodId is int requested ? openPeriods.FirstOrDefault(x => x.Id == requested) : null) ?? openPeriods[0];

        var sections = await registrations.GetOpenSectionsAsync(period.Id, student.CurriculumId, ct);
        var existing = await registrations.GetRegistrationsAsync(student.StudentId, period.Id, ct);
        var passed = await registrations.GetPassedCourseIdsAsync(student.StudentId, ct);
        var prerequisites = await registrations.GetPrerequisitesAsync(sections.Select(x => x.CourseId).ToList(), ct);
        var schedules = await registrations.GetPublishedSchedulesAsync(period.SemesterId, ct);
        var scheduleMap = schedules.GroupBy(x => x.CourseSectionId)
            .ToDictionary(g => g.Key, g => FormatSchedule(g));

        var periodEntity = new RegistrationPeriod
        {
            Id = period.Id, SemesterId = period.SemesterId, TrainingTypeId = student.TrainingTypeId,
            OpenAt = period.OpenAt, CloseAt = period.CloseAt, MinCredits = period.MinCredits, MaxCredits = period.MaxCredits,
        };

        var available = sections.Select(s =>
        {
            var reason = GetBlockReason(s, existing, passed, prerequisites, schedules, periodEntity);
            return new RegistrationSectionDetailDto(s.Id, s.Code, s.CourseId, s.CourseCode, s.CourseName, s.Credits,
                s.MaxStudents, s.RegisteredCount, reason is null, reason == "Trùng lịch.", reason,
                s.LecturerName, scheduleMap.GetValueOrDefault(s.Id));
        }).ToList();

        var active = existing.Where(x => x.Status == RegistrationStatus.Active)
            .Select(x => new CourseRegistrationDetailDto(x.Id, x.CourseSectionId, x.SectionCode, x.CourseId, x.CourseCode,
                x.CourseName, x.Credits, x.Status, Utc(x.RegisteredAt), x.LecturerName, scheduleMap.GetValueOrDefault(x.CourseSectionId)))
            .ToList();

        var currentCredits = active.Sum(x => x.Credits);
        return new(student.StudentCode, student.FullName, student.TrainingTypeName, period, openPeriods, currentCredits, available, active);
    }

    public async Task<List<RegistrationSectionDto>> GetAvailableSectionsAsync(CancellationToken ct)
    {
        var (student, period) = await RequireOpenContextAsync(ct);
        var sections = await registrations.GetOpenSectionsAsync(period.Id, student.CurriculumId, ct);
        var existing = await registrations.GetRegistrationsAsync(student.StudentId, period.Id, ct);
        var passed = await registrations.GetPassedCourseIdsAsync(student.StudentId, ct);
        var prerequisites = await registrations.GetPrerequisitesAsync(sections.Select(x => x.CourseId).ToList(), ct);
        var schedules = await registrations.GetPublishedSchedulesAsync(period.SemesterId, ct);
        return sections.Select(s => MapAvailable(s, existing, passed, prerequisites, schedules, period)).ToList();
    }

    public async Task<List<CourseRegistrationDto>> GetMyRegistrationsAsync(CancellationToken ct)
    {
        var student = await RequireStudentAsync(ct);
        var period = await registrations.FindOpenPeriodAsync(student.TrainingTypeId, DateTime.UtcNow, ct);
        if (period is null) return [];
        return (await registrations.GetRegistrationsAsync(student.StudentId, period.Id, ct))
            .Where(x => x.Status == RegistrationStatus.Active)
            .Select(x => new CourseRegistrationDto(x.Id, x.CourseSectionId, x.SectionCode, x.CourseId, x.CourseCode,
                x.CourseName, x.Credits, x.Status, x.RegisteredAt)).ToList();
    }

    public async Task<CourseRegistrationDto> RegisterAsync(int courseSectionId, CancellationToken ct) =>
        await RegisterAsync(courseSectionId, null, ct);

    public async Task<CourseRegistrationDto> RegisterAsync(int courseSectionId, int? periodId, CancellationToken ct)
    {
        var (student, period) = await RequireOpenContextAsync(periodId, ct);
        RegistrationSectionData? section = null;
        CourseRegistration? registration = null;
        await registrations.ExecuteInTransactionAsync(async () =>
        {
            var sections = await registrations.GetOpenSectionsAsync(period.Id, student.CurriculumId, ct);
            section = sections.FirstOrDefault(x => x.Id == courseSectionId)
                ?? throw new AppException(422, "Lớp học phần không nằm trong danh sách được phép đăng ký.", "courseSectionId");
            var existing = await registrations.GetRegistrationsAsync(student.StudentId, period.Id, ct);
            var passed = await registrations.GetPassedCourseIdsAsync(student.StudentId, ct);
            var prerequisites = await registrations.GetPrerequisitesAsync([section.CourseId], ct);
            EnsureEligible(section, existing, passed, prerequisites, await registrations.GetPublishedSchedulesAsync(period.SemesterId, ct), period);
            if (!await registrations.TryReserveSeatAsync(courseSectionId, ct))
                throw new AppException(422, "Lớp học phần đã đủ sĩ số.");
            registration = new CourseRegistration
            {
                StudentId = student.StudentId,
                CourseSectionId = courseSectionId,
                RegistrationPeriodId = period.Id,
                Status = RegistrationStatus.Active,
                RegisteredAt = DateTime.UtcNow,
            };
            registrations.AddRegistration(registration);
            await registrations.SaveAsync(ct);
        }, ct);
        if (section is null || registration is null) throw new AppException(500, "Không tạo được đăng ký.");
        return new CourseRegistrationDto(registration.Id, section.Id, section.Code, section.CourseId, section.CourseCode,
            section.CourseName, section.Credits, registration.Status, registration.RegisteredAt);
    }

    public async Task<CourseRegistrationDto> SwitchAsync(int registrationId, int newCourseSectionId, CancellationToken ct)
    {
        var student = await RequireStudentAsync(ct);
        var oldRegistration = await registrations.FindActiveRegistrationAsync(registrationId, student.StudentId, ct)
            ?? throw new AppException(404, "Không tìm thấy đăng ký học phần.");
        var period = await registrations.FindPeriodAsync(oldRegistration.RegistrationPeriodId, ct)
            ?? throw new AppException(404, "Không tìm thấy đợt đăng ký.");
        var now = DateTime.UtcNow;
        if (now < period.OpenAt || now >= period.CloseAt)
            throw new AppException(422, "Đã hết thời hạn hủy hoặc điều chỉnh đăng ký.");
        if (oldRegistration.CourseSectionId == newCourseSectionId)
            throw new AppException(422, "Lớp học phần mới trùng với lớp đang đăng ký.", "courseSectionId");

        RegistrationSectionData? newSection = null;
        CourseRegistration? created = null;
        await registrations.ExecuteInTransactionAsync(async () =>
        {
            var sections = await registrations.GetOpenSectionsAsync(period.Id, student.CurriculumId, ct);
            newSection = sections.FirstOrDefault(x => x.Id == newCourseSectionId)
                ?? throw new AppException(422, "Lớp học phần không nằm trong danh sách được phép đăng ký.", "courseSectionId");
            var existing = (await registrations.GetRegistrationsAsync(student.StudentId, period.Id, ct))
                .Where(x => x.Id != oldRegistration.Id).ToList();
            var passed = await registrations.GetPassedCourseIdsAsync(student.StudentId, ct);
            var prerequisites = await registrations.GetPrerequisitesAsync([newSection.CourseId], ct);
            EnsureEligible(newSection, existing, passed, prerequisites, await registrations.GetPublishedSchedulesAsync(period.SemesterId, ct), period);

            if (!await registrations.TryReserveSeatAsync(newCourseSectionId, ct))
                throw new AppException(422, "Lớp học phần mới đã đủ sĩ số.");
            if (!await registrations.TryReleaseSeatAsync(oldRegistration.CourseSectionId, ct))
                throw new AppException(409, "Sĩ số lớp cũ đã thay đổi, vui lòng thử lại.");

            oldRegistration.Status = RegistrationStatus.Cancelled;
            created = new CourseRegistration
            {
                StudentId = student.StudentId,
                CourseSectionId = newCourseSectionId,
                RegistrationPeriodId = period.Id,
                Status = RegistrationStatus.Active,
                RegisteredAt = now,
            };
            registrations.AddRegistration(created);
            await registrations.SaveAsync(ct);
        }, ct);

        if (newSection is null || created is null) throw new AppException(500, "Không đổi được lớp học phần.");
        return new CourseRegistrationDto(created.Id, newSection.Id, newSection.Code, newSection.CourseId, newSection.CourseCode,
            newSection.CourseName, newSection.Credits, created.Status, created.RegisteredAt);
    }

    public async Task CancelAsync(int id, CancellationToken ct)
    {
        var student = await RequireStudentAsync(ct);
        var registration = await registrations.FindActiveRegistrationAsync(id, student.StudentId, ct)
            ?? throw new AppException(404, "Không tìm thấy đăng ký học phần.");
        var period = await registrations.FindPeriodAsync(registration.RegistrationPeriodId, ct)
            ?? throw new AppException(404, "Không tìm thấy đợt đăng ký.");
        if (DateTime.UtcNow >= period.CloseAt) throw new AppException(422, "Đã hết thời hạn hủy hoặc điều chỉnh đăng ký.");

        await registrations.ExecuteInTransactionAsync(async () =>
        {
            if (!await registrations.TryReleaseSeatAsync(registration.CourseSectionId, ct))
                throw new AppException(409, "Sĩ số lớp đã thay đổi, vui lòng thử lại.");
            registration.Status = RegistrationStatus.Cancelled;
            await registrations.SaveAsync(ct);
        }, ct);
    }

    public async Task<PagedResult<StaffRegistrationDto>> SearchStaffRegistrationsAsync(int? semesterId, int? periodId,
        int? sectionId, RegistrationStatus? status, string? search, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Clamp(page, 1, 100_000);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var (items, total) = await registrations.SearchStaffRegistrationsAsync(semesterId, periodId, sectionId, status, search?.Trim(), page, pageSize, ct);
        return new(items, page, pageSize, total);
    }

    public async Task<RegistrationStatisticsDto> GetPeriodStatisticsAsync(int periodId, CancellationToken ct)
    {
        var period = await registrations.FindPeriodAsync(periodId, ct)
            ?? throw new AppException(404, "Không tìm thấy đợt đăng ký.");
        return await registrations.GetPeriodStatisticsAsync(period, ct);
    }

    public async Task<List<SectionResultDto>> GetSectionResultsAsync(int sectionId, CancellationToken ct)
    {
        if (!await registrations.SectionExistsAsync(sectionId, ct))
            throw new AppException(404, "Không tìm thấy lớp học phần.");
        return await registrations.GetSectionResultsAsync(sectionId, ct);
    }

    public async Task<List<SectionResultDto>> SaveSectionResultsAsync(int sectionId, SaveSectionResultsRequest request, CancellationToken ct)
    {
        if (!await registrations.SectionExistsAsync(sectionId, ct))
            throw new AppException(404, "Không tìm thấy lớp học phần.");
        var active = await registrations.GetActiveSectionRegistrationsAsync(sectionId, ct);
        var activeIds = active.Select(x => x.Id).ToHashSet();
        var itemIds = request.Items.Select(x => x.CourseRegistrationId).ToList();
        if (itemIds.Distinct().Count() != itemIds.Count)
            throw new AppException(422, "Danh sách kết quả có đăng ký bị trùng.");
        if (itemIds.Any(id => !activeIds.Contains(id)))
            throw new AppException(422, "Có đăng ký không thuộc lớp học phần hoặc đã hủy.");

        var existingResults = (await registrations.GetCourseResultsByRegistrationIdsAsync(itemIds, ct))
            .ToDictionary(x => x.CourseRegistrationId);

        foreach (var item in request.Items)
        {
            if (item.TotalScore is decimal s && (s < 0m || s > 10m))
                throw new AppException(422, "Điểm tổng kết phải nằm trong khoảng 0 đến 10.");

            if (existingResults.TryGetValue(item.CourseRegistrationId, out var result))
            {
                if (result.PublishedAt is not null)
                    throw new AppException(422, "Kết quả đã công bố, không thể chỉnh sửa.");
                result.TotalScore = item.TotalScore;
                result.IsPassed = item.TotalScore is not null && item.IsPassed;
            }
            else if (item.TotalScore is not null || item.IsPassed)
            {
                registrations.AddCourseResult(new CourseResult
                {
                    CourseRegistrationId = item.CourseRegistrationId,
                    TotalScore = item.TotalScore,
                    IsPassed = item.TotalScore is not null && item.IsPassed,
                });
            }
        }

        await registrations.SaveAsync(ct);
        return await registrations.GetSectionResultsAsync(sectionId, ct);
    }

    public async Task<List<SectionResultDto>> PublishSectionResultsAsync(int sectionId, CancellationToken ct)
    {
        if (!await registrations.SectionExistsAsync(sectionId, ct))
            throw new AppException(404, "Không tìm thấy lớp học phần.");
        var active = await registrations.GetActiveSectionRegistrationsAsync(sectionId, ct);
        var results = await registrations.GetCourseResultsByRegistrationIdsAsync(active.Select(x => x.Id).ToList(), ct);
        var pending = results.Where(r => r.TotalScore is not null && r.PublishedAt is null).ToList();
        if (pending.Count == 0)
            throw new AppException(422, "Chưa có kết quả đã nhập điểm để công bố.");

        var now = DateTime.UtcNow;
        foreach (var result in pending) result.PublishedAt = now;
        await registrations.SaveAsync(ct);
        return await registrations.GetSectionResultsAsync(sectionId, ct);
    }

    private async Task<(RegistrationStudent Student, RegistrationPeriod Period)> RequireOpenContextAsync(CancellationToken ct) =>
        await RequireOpenContextAsync(null, ct);

    private async Task<(RegistrationStudent Student, RegistrationPeriod Period)> RequireOpenContextAsync(int? periodId, CancellationToken ct)
    {
        var student = await RequireStudentAsync(ct);
        var now = DateTime.UtcNow;
        RegistrationPeriod? period;
        if (periodId is int id)
        {
            var found = await registrations.FindPeriodAsync(id, ct);
            period = found is not null && found.TrainingTypeId == student.TrainingTypeId && found.OpenAt <= now && now < found.CloseAt
                ? found : null;
        }
        else
        {
            period = await registrations.FindOpenPeriodAsync(student.TrainingTypeId, now, ct);
        }
        return (student, period ?? throw new AppException(422, "Hiện không có đợt đăng ký đang mở cho hệ đào tạo của người học."));
    }

    private async Task<RegistrationStudent> RequireStudentAsync(CancellationToken ct)
    {
        if (currentUser.UserId is not int userId) throw new AppException(401, "Cần đăng nhập bằng tài khoản người học.");
        var student = await registrations.FindStudentByUserIdAsync(userId, ct)
            ?? throw new AppException(422, "Tài khoản chưa được liên kết với hồ sơ người học.");
        if (student.Status != StudentStatus.Studying) throw new AppException(422, "Người học không ở trạng thái được đăng ký.");
        return student;
    }

    private static RegistrationSectionDto MapAvailable(RegistrationSectionData section, List<RegisteredCourseData> existing,
        HashSet<int> passed, List<RegistrationPrerequisite> prerequisites, List<RegistrationSchedule> schedules, RegistrationPeriod period)
    {
        var reason = GetBlockReason(section, existing, passed, prerequisites, schedules, period);
        return new(section.Id, section.Code, section.CourseId, section.CourseCode, section.CourseName, section.Credits,
            section.MaxStudents, section.RegisteredCount, reason is null, reason == "Trùng lịch.", reason);
    }

    private static void EnsureEligible(RegistrationSectionData section, List<RegisteredCourseData> existing, HashSet<int> passed,
        List<RegistrationPrerequisite> prerequisites, List<RegistrationSchedule> schedules, RegistrationPeriod period)
    {
        var reason = GetBlockReason(section, existing, passed, prerequisites, schedules, period);
        if (reason is not null) throw new AppException(422, reason);
    }

    private static string? GetBlockReason(RegistrationSectionData section, List<RegisteredCourseData> existing, HashSet<int> passed,
        List<RegistrationPrerequisite> prerequisites, List<RegistrationSchedule> schedules, RegistrationPeriod period)
    {
        if (existing.Any(x => x.Status == RegistrationStatus.Active && x.CourseSectionId == section.Id)) return "Học phần đã được đăng ký.";
        if (existing.Any(x => x.Status == RegistrationStatus.Active && x.CourseId == section.CourseId)) return "Đã đăng ký một lớp khác của học phần này.";
        var missing = prerequisites.Where(x => x.CourseId == section.CourseId && x.Type == PrerequisiteType.Prerequisite)
            .Where(x => !passed.Contains(x.RequiredCourseId)).ToList();
        if (missing.Count > 0) return "Chưa đạt học phần tiên quyết.";
        var currentCredits = existing.Where(x => x.Status == RegistrationStatus.Active).Sum(x => x.Credits);
        if (period.MaxCredits is decimal max && currentCredits + section.Credits > max) return "Vượt giới hạn tín chỉ.";
        if (section.RegisteredCount >= section.MaxStudents) return "Lớp học phần đã đủ sĩ số.";
        var candidateSlots = schedules.Where(x => x.CourseSectionId == section.Id).ToList();
        var existingSectionIds = existing.Where(x => x.Status == RegistrationStatus.Active).Select(x => x.CourseSectionId).ToHashSet();
        if (candidateSlots.Any(candidate => schedules.Where(x => existingSectionIds.Contains(x.CourseSectionId)).Any(current => Overlaps(candidate, current))))
            return "Trùng lịch.";
        return null;
    }

    private static bool Overlaps(RegistrationSchedule first, RegistrationSchedule second) =>
        first.DayOfWeek == second.DayOfWeek &&
        first.StartPeriod < second.StartPeriod + second.PeriodCount &&
        second.StartPeriod < first.StartPeriod + first.PeriodCount &&
        first.StartWeek <= second.EndWeek && second.StartWeek <= first.EndWeek;

    private static string FormatSchedule(IEnumerable<RegistrationSchedule> slots) =>
        string.Join("; ", slots.OrderBy(x => x.DayOfWeek).ThenBy(x => x.StartPeriod).Select(x =>
            $"{(x.DayOfWeek == 7 ? "CN" : $"T{x.DayOfWeek + 1}")} (Tiết {x.StartPeriod}–{x.StartPeriod + x.PeriodCount - 1}, Tr.{x.StartWeek}–{x.EndWeek})"));

    private static DateTime Utc(DateTime dt) => DateTime.SpecifyKind(dt, DateTimeKind.Utc);

    private static RegistrationPeriodDto Map(RegistrationPeriod p) => Map(p, 0);

    private static RegistrationPeriodDto Map(RegistrationPeriod p, int openSectionCount) =>
        new(p.Id, p.SemesterId, p.TrainingTypeId!.Value, Utc(p.OpenAt), Utc(p.CloseAt), p.MinCredits, p.MaxCredits, openSectionCount);
}
