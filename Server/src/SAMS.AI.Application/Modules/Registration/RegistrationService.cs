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
    decimal? MinCredits, decimal? MaxCredits);

public record RegistrationSectionDto(int Id, string Code, int CourseId, string CourseCode, string CourseName,
    decimal Credits, int MaxStudents, int RegisteredCount, bool PrerequisitesMet, bool HasScheduleConflict,
    string? BlockReason);

public record CourseRegistrationDto(int Id, int CourseSectionId, string SectionCode, int CourseId, string CourseCode,
    string CourseName, decimal Credits, RegistrationStatus Status, DateTime RegisteredAt);

public record RegistrationStudent(int StudentId, int CurriculumId, int TrainingTypeId, StudentStatus Status);
public record RegistrationSectionData(int Id, string Code, int CourseId, string CourseCode, string CourseName,
    decimal Credits, int MaxStudents, int RegisteredCount);
public record RegistrationPrerequisite(int CourseId, int RequiredCourseId, PrerequisiteType Type);
public record RegisteredCourseData(int Id, int CourseSectionId, int CourseId, string SectionCode, string CourseCode,
    string CourseName, decimal Credits, RegistrationStatus Status, DateTime RegisteredAt);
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
    Task<List<RegistrationSectionData>> GetOpenSectionsAsync(int periodId, int curriculumId, CancellationToken ct);
    Task<List<RegistrationPrerequisite>> GetPrerequisitesAsync(IReadOnlyCollection<int> courseIds, CancellationToken ct);
    Task<HashSet<int>> GetPassedCourseIdsAsync(int studentId, CancellationToken ct);
    Task<List<RegisteredCourseData>> GetRegistrationsAsync(int studentId, int periodId, CancellationToken ct);
    Task<List<RegistrationSchedule>> GetPublishedSchedulesAsync(int semesterId, CancellationToken ct);
    Task<CourseRegistration?> FindActiveRegistrationAsync(int id, int studentId, CancellationToken ct);
    Task<bool> TryReserveSeatAsync(int sectionId, CancellationToken ct);
    Task<bool> TryReleaseSeatAsync(int sectionId, CancellationToken ct);
    void AddRegistration(CourseRegistration registration);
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
        return new(items.Select(Map).ToList(), page, pageSize, total);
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

    public async Task<CourseRegistrationDto> RegisterAsync(int courseSectionId, CancellationToken ct)
    {
        var (student, period) = await RequireOpenContextAsync(ct);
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

    private async Task<(RegistrationStudent Student, RegistrationPeriod Period)> RequireOpenContextAsync(CancellationToken ct)
    {
        var student = await RequireStudentAsync(ct);
        var period = await registrations.FindOpenPeriodAsync(student.TrainingTypeId, DateTime.UtcNow, ct)
            ?? throw new AppException(422, "Hiện không có đợt đăng ký đang mở cho hệ đào tạo của người học.");
        return (student, period);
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
            section.MaxStudents, section.RegisteredCount, reason is null, reason == "Trùng lịch", reason);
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

    private static RegistrationPeriodDto Map(RegistrationPeriod p) =>
        new(p.Id, p.SemesterId, p.TrainingTypeId!.Value, p.OpenAt, p.CloseAt, p.MinCredits, p.MaxCredits);
}
