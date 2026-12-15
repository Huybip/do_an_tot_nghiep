using System.ComponentModel.DataAnnotations;
using SAMS.AI.Application.Modules.Catalogs;
using SAMS.AI.Domain;

namespace SAMS.AI.Application.Modules.Academic;

public record CurriculumCourseDto(
    [Range(1, int.MaxValue)] int CourseId, bool IsRequired, [MaxLength(50)] string? ElectiveGroup, [Range(1, 12)] int? SuggestedTerm);

public record CurriculumRequest(
    [Range(1, int.MaxValue)] int MajorId,
    [Range(1, int.MaxValue)] int CohortId,
    [Range(1, int.MaxValue)] int EducationLevelId,
    [Range(1, int.MaxValue)] int TrainingTypeId,
    [Range(1, 99)] int Version,
    [Range(1, 500)] decimal RequiredCredits,
    [Required] List<CurriculumCourseDto> Courses);

public record CurriculumDto(int Id, int MajorId, int CohortId, int EducationLevelId, int TrainingTypeId, int Version,
    decimal RequiredCredits, CurriculumStatus Status, List<CurriculumCourseDto> Courses);

public interface ICurriculumRepository
{
    Task<(List<Curriculum> Items, int Total)> SearchAsync(int page, int pageSize, CancellationToken ct);
    Task<Curriculum?> FindAsync(int id, CancellationToken ct);
    Task<bool> ExistsAsync(int majorId, int cohortId, int levelId, int typeId, int version, int? exceptId, CancellationToken ct);
    Task<int> NextVersionAsync(int majorId, int cohortId, int levelId, int typeId, CancellationToken ct);
    Task<Dictionary<int, List<CurriculumCourseDto>>> GetCoursesAsync(IReadOnlyCollection<int> ids, CancellationToken ct);
    Task SetCoursesAsync(int curriculumId, IReadOnlyCollection<CurriculumCourseDto> items, CancellationToken ct);
    void Add(Curriculum curriculum);
    void Remove(Curriculum curriculum);
    Task SaveAsync(CancellationToken ct);
}

public class CurriculumService(ICurriculumRepository curricula, ICourseRepository courses, IRepository<Major> majors,
    IRepository<Cohort> cohorts, IRepository<EducationLevel> levels, IRepository<TrainingType> types)
{
    public async Task<PagedResult<CurriculumDto>> SearchAsync(int page, int pageSize, CancellationToken ct)
    {
        page = Math.Clamp(page, 1, 100_000);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var (items, total) = await curricula.SearchAsync(page, pageSize, ct);
        var list = await curricula.GetCoursesAsync(items.Select(x => x.Id).ToList(), ct);
        return new(items.Select(c => Map(c, list.GetValueOrDefault(c.Id) ?? [])).ToList(), page, pageSize, total);
    }

    public async Task<CurriculumDto> SaveAsync(int? id, CurriculumRequest r, CancellationToken ct)
    {
        Curriculum entity;
        if (id is int existing)
        {
            entity = await RequireAsync(existing, ct);
            if (entity.Status != CurriculumStatus.Draft)
                throw new AppException(422, "Chương trình đã duyệt, hãy tạo phiên bản mới để sửa.");
        }
        else entity = new Curriculum { Status = CurriculumStatus.Draft };

        if (await majors.FindAsync(r.MajorId, ct) is null) throw new AppException(422, "Không tìm thấy ngành.", "majorId");
        if (await cohorts.FindAsync(r.CohortId, ct) is null) throw new AppException(422, "Không tìm thấy khóa tuyển sinh.", "cohortId");
        if (await levels.FindAsync(r.EducationLevelId, ct) is null) throw new AppException(422, "Không tìm thấy trình độ.", "educationLevelId");
        if (await types.FindAsync(r.TrainingTypeId, ct) is null) throw new AppException(422, "Không tìm thấy loại hình.", "trainingTypeId");
        if (await curricula.ExistsAsync(r.MajorId, r.CohortId, r.EducationLevelId, r.TrainingTypeId, r.Version, id, ct))
            throw new AppException(409, "Phiên bản này đã tồn tại.", "version");
        var list = await CheckCoursesAsync(r.Courses, ct);

        entity.MajorId = r.MajorId;
        entity.CohortId = r.CohortId;
        entity.EducationLevelId = r.EducationLevelId;
        entity.TrainingTypeId = r.TrainingTypeId;
        entity.Version = r.Version;
        entity.RequiredCredits = r.RequiredCredits;
        if (id is null) curricula.Add(entity);
        await curricula.SaveAsync(ct);
        await curricula.SetCoursesAsync(entity.Id, list, ct);
        await curricula.SaveAsync(ct);
        return Map(entity, list);
    }

    public async Task<CurriculumDto> ApproveAsync(int id, CancellationToken ct)
    {
        var entity = await RequireAsync(id, ct);
        if (entity.Status != CurriculumStatus.Draft) throw new AppException(422, "Chương trình không ở trạng thái nháp.");
        var list = (await curricula.GetCoursesAsync([id], ct)).GetValueOrDefault(id) ?? [];
        if (list.Count == 0) throw new AppException(422, "Chương trình chưa có học phần nào.");
        var credits = await courses.GetCreditsAsync(list.Select(x => x.CourseId).ToList(), ct);
        var total = list.Sum(x => credits.GetValueOrDefault(x.CourseId));
        // Proposed rule, pending OPEN-019.
        if (total < entity.RequiredCredits)
            throw new AppException(422, $"Tổng tín chỉ học phần ({total}) thấp hơn tín chỉ yêu cầu ({entity.RequiredCredits}).");
        entity.Status = CurriculumStatus.Approved;
        await curricula.SaveAsync(ct);
        return Map(entity, list);
    }

    public async Task<CurriculumDto> NewVersionAsync(int id, CancellationToken ct)
    {
        var source = await RequireAsync(id, ct);
        var list = (await curricula.GetCoursesAsync([id], ct)).GetValueOrDefault(id) ?? [];
        var copy = new Curriculum
        {
            MajorId = source.MajorId, CohortId = source.CohortId, EducationLevelId = source.EducationLevelId,
            TrainingTypeId = source.TrainingTypeId, RequiredCredits = source.RequiredCredits, Status = CurriculumStatus.Draft,
            Version = await curricula.NextVersionAsync(source.MajorId, source.CohortId, source.EducationLevelId, source.TrainingTypeId, ct),
        };
        curricula.Add(copy);
        await curricula.SaveAsync(ct);
        await curricula.SetCoursesAsync(copy.Id, list, ct);
        await curricula.SaveAsync(ct);
        return Map(copy, list);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await RequireAsync(id, ct);
        if (entity.Status != CurriculumStatus.Draft) throw new AppException(422, "Chỉ xóa được chương trình ở trạng thái nháp.");
        await curricula.SetCoursesAsync(id, [], ct);
        curricula.Remove(entity);
        await curricula.SaveAsync(ct);
    }

    private async Task<List<CurriculumCourseDto>> CheckCoursesAsync(List<CurriculumCourseDto> items, CancellationToken ct)
    {
        var ids = items.Select(x => x.CourseId).ToList();
        if (ids.Distinct().Count() != ids.Count) throw new AppException(422, "Một học phần xuất hiện nhiều lần.", "courses");
        if ((await courses.GetCreditsAsync(ids, ct)).Count != ids.Count) throw new AppException(422, "Có học phần không tồn tại.", "courses");
        return items.Select(x => x with { ElectiveGroup = x.IsRequired || string.IsNullOrWhiteSpace(x.ElectiveGroup) ? null : x.ElectiveGroup.Trim() }).ToList();
    }

    private async Task<Curriculum> RequireAsync(int id, CancellationToken ct) =>
        await curricula.FindAsync(id, ct) ?? throw new AppException(404, "Không tìm thấy chương trình.");

    private static CurriculumDto Map(Curriculum c, List<CurriculumCourseDto> list) =>
        new(c.Id, c.MajorId, c.CohortId, c.EducationLevelId, c.TrainingTypeId, c.Version, c.RequiredCredits, c.Status, list);
}
