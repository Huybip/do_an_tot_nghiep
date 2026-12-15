using System.ComponentModel.DataAnnotations;
using SAMS.AI.Application.Modules.Catalogs;
using SAMS.AI.Domain;

namespace SAMS.AI.Application.Modules.Academic;

public record PrerequisiteDto([Range(1, int.MaxValue)] int RequiredCourseId, [EnumDataType(typeof(PrerequisiteType))] PrerequisiteType Type);
public record PrerequisiteEdge(int CourseId, int RequiredCourseId, PrerequisiteType Type);

public record CourseRequest(
    [Required, MaxLength(20)] string Code,
    [Required, MaxLength(200)] string Name,
    [Range(0.5, 30)] decimal Credits,
    [Range(0, 1000)] int TheoryPeriods,
    [Range(0, 1000)] int PracticePeriods,
    List<PrerequisiteDto>? Prerequisites,
    int? RequiredRoomTypeId = null);

public record CourseDto(int Id, string Code, string Name, decimal Credits, int TheoryPeriods, int PracticePeriods, List<PrerequisiteDto> Prerequisites, int? RequiredRoomTypeId);

public interface ICourseRepository
{
    Task<(List<Course> Items, int Total)> SearchAsync(string? search, int page, int pageSize, CancellationToken ct);
    Task<Course?> FindAsync(int id, CancellationToken ct);
    Task<bool> CodeExistsAsync(string code, int? exceptId, CancellationToken ct);
    /// <summary>Credits by course id; ids that do not exist are missing from the result.</summary>
    Task<Dictionary<int, decimal>> GetCreditsAsync(IReadOnlyCollection<int> ids, CancellationToken ct);
    Task<Dictionary<int, List<PrerequisiteDto>>> GetPrerequisitesAsync(IReadOnlyCollection<int> courseIds, CancellationToken ct);
    Task<List<PrerequisiteEdge>> GetEdgesAsync(CancellationToken ct);
    Task SetPrerequisitesAsync(int courseId, IReadOnlyCollection<PrerequisiteDto> items, CancellationToken ct);
    Task<bool> IsUsedAsync(int courseId, CancellationToken ct);
    void Add(Course course);
    void Remove(Course course);
    Task SaveAsync(CancellationToken ct);
}

public class CourseService(ICourseRepository courses, IRepository<RoomType> roomTypes)
{
    public async Task<PagedResult<CourseDto>> SearchAsync(string? search, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Clamp(page, 1, 100_000);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var (items, total) = await courses.SearchAsync(search?.Trim(), page, pageSize, ct);
        var prerequisites = await courses.GetPrerequisitesAsync(items.Select(x => x.Id).ToList(), ct);
        return new(items.Select(c => Map(c, prerequisites.GetValueOrDefault(c.Id) ?? [])).ToList(), page, pageSize, total);
    }

    public async Task<CourseDto> SaveAsync(int? id, CourseRequest request, CancellationToken ct)
    {
        Course course;
        if (id is int existing)
            course = await courses.FindAsync(existing, ct) ?? throw new AppException(404, "Không tìm thấy học phần.");
        else
            course = new Course();

        var code = request.Code.Trim().ToUpperInvariant();
        if (await courses.CodeExistsAsync(code, id, ct)) throw new AppException(409, "Mã học phần đã tồn tại.", "code");
        if (request.TheoryPeriods + request.PracticePeriods == 0)
            throw new AppException(422, "Học phần cần ít nhất một tiết.", "theoryPeriods");
        var prerequisites = (request.Prerequisites ?? []).Distinct().ToList();
        await CheckPrerequisitesAsync(id ?? 0, prerequisites, ct);
        if (request.RequiredRoomTypeId is int roomTypeId && await roomTypes.FindAsync(roomTypeId, ct) is null)
            throw new AppException(422, "Không tìm thấy loại phòng.", "requiredRoomTypeId");

        course.Code = code;
        course.Name = request.Name.Trim();
        course.Credits = request.Credits;
        course.TheoryPeriods = request.TheoryPeriods;
        course.PracticePeriods = request.PracticePeriods;
        course.RequiredRoomTypeId = request.RequiredRoomTypeId;
        if (id is null) courses.Add(course);
        await courses.SaveAsync(ct);
        await courses.SetPrerequisitesAsync(course.Id, prerequisites, ct);
        await courses.SaveAsync(ct);
        return Map(course, prerequisites);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var course = await courses.FindAsync(id, ct) ?? throw new AppException(404, "Không tìm thấy học phần.");
        if (await courses.IsUsedAsync(id, ct)) throw new AppException(422, "Học phần đang được chương trình hoặc học phần khác sử dụng.");
        await courses.SetPrerequisitesAsync(id, [], ct);
        courses.Remove(course);
        await courses.SaveAsync(ct);
    }

    private async Task CheckPrerequisitesAsync(int courseId, List<PrerequisiteDto> items, CancellationToken ct)
    {
        if (items.Any(x => x.RequiredCourseId == courseId))
            throw new AppException(422, "Học phần không thể là điều kiện của chính nó.", "prerequisites");
        var ids = items.Select(x => x.RequiredCourseId).Distinct().ToList();
        if ((await courses.GetCreditsAsync(ids, ct)).Count != ids.Count)
            throw new AppException(422, "Có học phần điều kiện không tồn tại.", "prerequisites");

        // Prerequisite and must-precede links may not loop; co-requisites may point at each other.
        var graph = (await courses.GetEdgesAsync(ct))
            .Where(e => e.Type != PrerequisiteType.Corequisite && e.CourseId != courseId)
            .ToLookup(e => e.CourseId, e => e.RequiredCourseId);
        var pending = new Stack<int>(items.Where(x => x.Type != PrerequisiteType.Corequisite).Select(x => x.RequiredCourseId));
        var seen = new HashSet<int>();
        while (pending.Count > 0)
        {
            var next = pending.Pop();
            if (next == courseId) throw new AppException(422, "Điều kiện học phần tạo thành vòng lặp.", "prerequisites");
            if (!seen.Add(next)) continue;
            foreach (var required in graph[next]) pending.Push(required);
        }
    }

    private static CourseDto Map(Course c, List<PrerequisiteDto> prerequisites) =>
        new(c.Id, c.Code, c.Name, c.Credits, c.TheoryPeriods, c.PracticePeriods, prerequisites, c.RequiredRoomTypeId);
}
