using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using SAMS.AI.Domain;

namespace SAMS.AI.Application.Modules.Catalogs;

public interface IRepository<T> where T : CodedEntity
{
    Task<(List<T> Items, int Total)> SearchAsync(string? search, int page, int pageSize, CancellationToken ct);
    Task<T?> FindAsync(int id, CancellationToken ct);
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct);
    Task<bool> IsReferencedAsync(int id, CancellationToken ct);
    void Add(T entity);
    void Remove(T entity);
    Task SaveAsync(CancellationToken ct);
}

public record CatalogRequest([Required, MaxLength(20)] string Code, [Required, MaxLength(200)] string Name);
public record MajorRequest([Required, MaxLength(20)] string Code, [Required, MaxLength(200)] string Name, [Range(1, int.MaxValue)] int DepartmentId, int? ParentMajorId)
    : CatalogRequest(Code, Name);
public record SemesterRequest([Required, MaxLength(20)] string Code, [Required, MaxLength(200)] string Name,
    [Required, RegularExpression(@"^\d{4}-\d{4}$")] string AcademicYear, DateOnly StartDate, DateOnly EndDate)
    : CatalogRequest(Code, Name);

public record CohortRequest([Required, MaxLength(20)] string Code, [Required, MaxLength(200)] string Name, [Range(1990, 2100)] int AdmissionYear)
    : CatalogRequest(Code, Name);
public record CohortDto(int Id, string Code, string Name, int AdmissionYear) : CatalogDto(Id, Code, Name);

public record CatalogDto(int Id, string Code, string Name);
public record MajorDto(int Id, string Code, string Name, int DepartmentId, int? ParentMajorId) : CatalogDto(Id, Code, Name);
public record SemesterDto(int Id, string Code, string Name, string AcademicYear, DateOnly StartDate, DateOnly EndDate)
    : CatalogDto(Id, Code, Name);

public class CatalogService<T, TRequest>(IRepository<T> repository)
    where T : CodedEntity, new() where TRequest : CatalogRequest
{
    public async Task<PagedResult<object>> SearchAsync(string? search, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Clamp(page, 1, 100_000);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var (items, total) = await repository.SearchAsync(search?.Trim(), page, pageSize, ct);
        return new(items.Select(Map).ToList(), page, pageSize, total);
    }

    public async Task<object> GetAsync(int id, CancellationToken ct) => Map(await RequireAsync(id, ct));

    public async Task<object> SaveAsync(int? id, TRequest request, CancellationToken ct)
    {
        var entity = id is int existing ? await RequireAsync(existing, ct) : new T();
        var code = request.Code.Trim().ToUpperInvariant();
        if (await repository.AnyAsync(x => x.Code == code && x.Id != entity.Id, ct))
            throw new AppException(409, "Mã đã tồn tại.", "code");
        await ApplyAsync(entity, request, ct);
        entity.Code = code;
        entity.Name = request.Name.Trim();
        if (id is null) repository.Add(entity);
        await repository.SaveAsync(ct);
        return Map(entity);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await RequireAsync(id, ct);
        // Soft delete bypasses foreign keys, so a record that is still referenced must be refused here.
        if (await repository.IsReferencedAsync(id, ct)) throw new AppException(422, "Đang được sử dụng ở dữ liệu khác, không thể xóa.");
        await CheckDeleteAsync(entity, ct);
        repository.Remove(entity);
        await repository.SaveAsync(ct);
    }

    protected virtual Task ApplyAsync(T entity, TRequest request, CancellationToken ct) => Task.CompletedTask;
    protected virtual Task CheckDeleteAsync(T entity, CancellationToken ct) => Task.CompletedTask;
    protected virtual object Map(T e) => new CatalogDto(e.Id, e.Code, e.Name);

    private async Task<T> RequireAsync(int id, CancellationToken ct) =>
        await repository.FindAsync(id, ct) ?? throw new AppException(404, "Không tìm thấy dữ liệu.");
}

public class MajorService(IRepository<Major> majors, IRepository<Department> departments)
    : CatalogService<Major, MajorRequest>(majors)
{
    private readonly IRepository<Major> _majors = majors;

    protected override async Task ApplyAsync(Major entity, MajorRequest request, CancellationToken ct)
    {
        if (await departments.FindAsync(request.DepartmentId, ct) is null)
            throw new AppException(422, "Không tìm thấy đơn vị quản lý.", "departmentId");

        // Two levels only: major -> specialisation.
        if (request.ParentMajorId is int parentId)
        {
            var parent = await _majors.FindAsync(parentId, ct);
            if (parent is null || parent.Id == entity.Id || parent.ParentMajorId is not null
                || (entity.Id != 0 && await _majors.AnyAsync(x => x.ParentMajorId == entity.Id, ct)))
                throw new AppException(422, "Ngành cha không hợp lệ.", "parentMajorId");
        }
        entity.DepartmentId = request.DepartmentId;
        entity.ParentMajorId = request.ParentMajorId;
    }

    protected override async Task CheckDeleteAsync(Major entity, CancellationToken ct)
    {
        if (await _majors.AnyAsync(x => x.ParentMajorId == entity.Id, ct))
            throw new AppException(422, "Ngành còn chuyên ngành.");
    }

    protected override object Map(Major e) => new MajorDto(e.Id, e.Code, e.Name, e.DepartmentId, e.ParentMajorId);
}

public class SemesterService(IRepository<Semester> repository) : CatalogService<Semester, SemesterRequest>(repository)
{
    protected override Task ApplyAsync(Semester entity, SemesterRequest request, CancellationToken ct)
    {
        if (request.EndDate <= request.StartDate)
            throw new AppException(422, "Ngày kết thúc phải sau ngày bắt đầu.", "endDate");
        entity.AcademicYear = request.AcademicYear;
        entity.StartDate = request.StartDate;
        entity.EndDate = request.EndDate;
        return Task.CompletedTask;
    }

    protected override object Map(Semester e) => new SemesterDto(e.Id, e.Code, e.Name, e.AcademicYear, e.StartDate, e.EndDate);
}

public class CohortService(IRepository<Cohort> repository) : CatalogService<Cohort, CohortRequest>(repository)
{
    protected override Task ApplyAsync(Cohort entity, CohortRequest request, CancellationToken ct)
    {
        entity.AdmissionYear = request.AdmissionYear;
        return Task.CompletedTask;
    }

    protected override object Map(Cohort e) => new CohortDto(e.Id, e.Code, e.Name, e.AdmissionYear);
}
