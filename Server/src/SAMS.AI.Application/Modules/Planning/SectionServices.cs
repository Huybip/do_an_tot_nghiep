using System.ComponentModel.DataAnnotations;
using SAMS.AI.Application.Modules.Academic;
using SAMS.AI.Application.Modules.Catalogs;
using SAMS.AI.Application.Modules.People;
using SAMS.AI.Domain;

namespace SAMS.AI.Application.Modules.Planning;

public record CourseSectionRequest(
    [Required, MaxLength(30)] string Code,
    [Range(1, int.MaxValue)] int CourseId,
    [Range(1, int.MaxValue)] int SemesterId,
    int? LecturerId,
    [Range(1, 1000)] int MaxStudents);

public record SetSectionStatusRequest([EnumDataType(typeof(SectionStatus))] SectionStatus Status, [MaxLength(500)] string? Reason);

public record CourseSectionDto(int Id, string Code, int CourseId, int SemesterId, int? LecturerId, string? LecturerName,
    int MaxStudents, int RegisteredCount, SectionStatus Status, string? CancelReason, string? Warning);

public interface ISectionRepository
{
    Task<(List<CourseSection> Items, int Total)> SearchAsync(string? search, int? semesterId, SectionStatus? status, int page, int pageSize, CancellationToken ct);
    Task<CourseSection?> FindAsync(int id, CancellationToken ct);
    Task<bool> CodeExistsAsync(int semesterId, string code, int? exceptId, CancellationToken ct);
    Task<bool> IsScheduledAsync(int sectionId, CancellationToken ct);
    Task<Dictionary<int, string>> GetLecturerNamesAsync(IReadOnlyCollection<int> lecturerIds, CancellationToken ct);
    void Add(CourseSection section);
    void Remove(CourseSection section);
    Task SaveAsync(CancellationToken ct);
}

public class SectionService(ISectionRepository sections, ICourseRepository courses, IRepository<Semester> semesters, ILecturerRepository lecturers)
{
    // Proposed transitions, pending OPEN-021.
    private static readonly Dictionary<SectionStatus, SectionStatus[]> Allowed = new()
    {
        [SectionStatus.Planned] = [SectionStatus.Open, SectionStatus.Cancelled],
        [SectionStatus.Open] = [SectionStatus.Planned, SectionStatus.Closed, SectionStatus.Cancelled],
        [SectionStatus.Closed] = [SectionStatus.Open, SectionStatus.Cancelled],
        [SectionStatus.Cancelled] = [],
    };

    public async Task<PagedResult<CourseSectionDto>> SearchAsync(string? search, int? semesterId, SectionStatus? status, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Clamp(page, 1, 100_000);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var (items, total) = await sections.SearchAsync(search?.Trim(), semesterId, status, page, pageSize, ct);
        var names = await NamesAsync(items, ct);
        return new(items.Select(s => Map(s, names, null)).ToList(), page, pageSize, total);
    }

    public async Task<CourseSectionDto> SaveAsync(int? id, CourseSectionRequest r, CancellationToken ct)
    {
        CourseSection section;
        if (id is int existing)
        {
            section = await RequireAsync(existing, ct);
            if (section.Status == SectionStatus.Cancelled) throw new AppException(422, "Lớp đã hủy, không sửa được.");
            if (section.RegisteredCount > 0 && (section.CourseId != r.CourseId || section.SemesterId != r.SemesterId))
                throw new AppException(422, "Lớp đã có người đăng ký, không đổi học phần hoặc học kỳ.");
            if (r.MaxStudents < section.RegisteredCount) throw new AppException(422, "Sĩ số tối đa thấp hơn số đã đăng ký.", "maxStudents");
        }
        else section = new CourseSection();

        if (await semesters.FindAsync(r.SemesterId, ct) is null) throw new AppException(422, "Không tìm thấy học kỳ.", "semesterId");
        if ((await courses.GetCreditsAsync([r.CourseId], ct)).Count == 0) throw new AppException(422, "Không tìm thấy học phần.", "courseId");
        var code = r.Code.Trim().ToUpperInvariant();
        if (await sections.CodeExistsAsync(r.SemesterId, code, id, ct)) throw new AppException(409, "Mã lớp đã tồn tại trong học kỳ này.", "code");

        string? warning = null;
        if (r.LecturerId is int lecturerId)
        {
            var lecturer = await lecturers.FindAsync(lecturerId, ct) ?? throw new AppException(422, "Không tìm thấy giảng viên.", "lecturerId");
            if (!lecturer.IsActive) throw new AppException(422, "Giảng viên đã ngừng công tác.", "lecturerId");
            var taught = (await lecturers.GetCourseIdsAsync([lecturerId], ct)).GetValueOrDefault(lecturerId) ?? [];
            if (!taught.Contains(r.CourseId)) warning = "Giảng viên chưa có học phần này trong chuyên môn.";
        }

        section.Code = code;
        section.CourseId = r.CourseId;
        section.SemesterId = r.SemesterId;
        section.LecturerId = r.LecturerId;
        section.MaxStudents = r.MaxStudents;
        if (id is null) sections.Add(section);
        await sections.SaveAsync(ct);
        return Map(section, await NamesAsync([section], ct), warning);
    }

    public async Task<CourseSectionDto> SetStatusAsync(int id, SetSectionStatusRequest r, CancellationToken ct)
    {
        var section = await RequireAsync(id, ct);
        if (!Allowed[section.Status].Contains(r.Status)) throw new AppException(422, "Không thể chuyển lớp sang trạng thái này.");
        if (r.Status is SectionStatus.Planned or SectionStatus.Cancelled && section.RegisteredCount > 0)
            throw new AppException(422, "Lớp đã có người đăng ký, cần xử lý đăng ký trước.");
        if (r.Status == SectionStatus.Cancelled && (r.Reason?.Trim().Length ?? 0) < 3)
            throw new AppException(422, "Cần nhập lý do hủy lớp.", "reason");

        section.Status = r.Status;
        section.CancelReason = r.Status == SectionStatus.Cancelled ? r.Reason!.Trim() : null;
        await sections.SaveAsync(ct);
        return Map(section, await NamesAsync([section], ct), null);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var section = await RequireAsync(id, ct);
        if (section.Status != SectionStatus.Planned || section.RegisteredCount > 0)
            throw new AppException(422, "Chỉ xóa được lớp dự kiến chưa có người đăng ký.");
        if (await sections.IsScheduledAsync(id, ct)) throw new AppException(422, "Lớp đã có trong thời khóa biểu.");
        sections.Remove(section);
        await sections.SaveAsync(ct);
    }

    private Task<Dictionary<int, string>> NamesAsync(IEnumerable<CourseSection> items, CancellationToken ct) =>
        sections.GetLecturerNamesAsync(items.Where(x => x.LecturerId is not null).Select(x => x.LecturerId!.Value).Distinct().ToList(), ct);

    private async Task<CourseSection> RequireAsync(int id, CancellationToken ct) =>
        await sections.FindAsync(id, ct) ?? throw new AppException(404, "Không tìm thấy lớp học phần.");

    private static CourseSectionDto Map(CourseSection s, Dictionary<int, string> names, string? warning) =>
        new(s.Id, s.Code, s.CourseId, s.SemesterId, s.LecturerId, s.LecturerId is int l ? names.GetValueOrDefault(l) : null,
            s.MaxStudents, s.RegisteredCount, s.Status, s.CancelReason, warning);
}

// ---- teaching plans ----
public record TeachingPlanRequest([Range(1, int.MaxValue)] int SemesterId, [Range(1, int.MaxValue)] int CourseId,
    [Range(1, int.MaxValue)] int CohortId, [Range(1, 10000)] int ExpectedStudents);
public record TeachingPlanDto(int Id, int SemesterId, int CourseId, int CohortId, int ExpectedStudents);

public interface ITeachingPlanRepository
{
    Task<(List<TeachingPlan> Items, int Total)> SearchAsync(int? semesterId, int page, int pageSize, CancellationToken ct);
    Task<TeachingPlan?> FindAsync(int id, CancellationToken ct);
    Task<bool> ExistsAsync(int semesterId, int courseId, int cohortId, int? exceptId, CancellationToken ct);
    void Add(TeachingPlan plan);
    void Remove(TeachingPlan plan);
    Task SaveAsync(CancellationToken ct);
}

public class TeachingPlanService(ITeachingPlanRepository plans, ICourseRepository courses, IRepository<Semester> semesters, IRepository<Cohort> cohorts)
{
    public async Task<PagedResult<TeachingPlanDto>> SearchAsync(int? semesterId, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Clamp(page, 1, 100_000);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var (items, total) = await plans.SearchAsync(semesterId, page, pageSize, ct);
        return new(items.Select(Map).ToList(), page, pageSize, total);
    }

    public async Task<TeachingPlanDto> SaveAsync(int? id, TeachingPlanRequest r, CancellationToken ct)
    {
        TeachingPlan plan;
        if (id is int existing) plan = await plans.FindAsync(existing, ct) ?? throw new AppException(404, "Không tìm thấy kế hoạch.");
        else plan = new TeachingPlan();

        if (await semesters.FindAsync(r.SemesterId, ct) is null) throw new AppException(422, "Không tìm thấy học kỳ.", "semesterId");
        if ((await courses.GetCreditsAsync([r.CourseId], ct)).Count == 0) throw new AppException(422, "Không tìm thấy học phần.", "courseId");
        if (await cohorts.FindAsync(r.CohortId, ct) is null) throw new AppException(422, "Không tìm thấy khóa tuyển sinh.", "cohortId");
        if (await plans.ExistsAsync(r.SemesterId, r.CourseId, r.CohortId, id, ct)) throw new AppException(409, "Kế hoạch này đã tồn tại.");

        plan.SemesterId = r.SemesterId;
        plan.CourseId = r.CourseId;
        plan.CohortId = r.CohortId;
        plan.ExpectedStudents = r.ExpectedStudents;
        if (id is null) plans.Add(plan);
        await plans.SaveAsync(ct);
        return Map(plan);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var plan = await plans.FindAsync(id, ct) ?? throw new AppException(404, "Không tìm thấy kế hoạch.");
        plans.Remove(plan);
        await plans.SaveAsync(ct);
    }

    private static TeachingPlanDto Map(TeachingPlan p) => new(p.Id, p.SemesterId, p.CourseId, p.CohortId, p.ExpectedStudents);
}
