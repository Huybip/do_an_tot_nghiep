using System.ComponentModel.DataAnnotations;
using SAMS.AI.Domain;

namespace SAMS.AI.Application.Modules.Organization;

public record DepartmentRequest(
    [Required, MaxLength(20)] string Code,
    [Required, MaxLength(200)] string Name,
    [EnumDataType(typeof(DepartmentType))] DepartmentType Type,
    int? ParentId);

public record DepartmentDto(int Id, string Code, string Name, DepartmentType Type, int? ParentId);

public class DepartmentService(IDepartmentRepository repository)
{
    public async Task<PagedResult<DepartmentDto>> SearchAsync(string? search, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Clamp(page, 1, 100_000);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var (items, total) = await repository.SearchAsync(search?.Trim(), page, pageSize, ct);
        return new(items.Select(Map).ToList(), page, pageSize, total);
    }

    public async Task<DepartmentDto> GetAsync(int id, CancellationToken ct) => Map(await RequireAsync(id, ct));

    public async Task<DepartmentDto> CreateAsync(DepartmentRequest request, CancellationToken ct)
    {
        var department = new Department();
        await ApplyAsync(department, request, ct);
        repository.Add(department);
        await repository.SaveAsync(ct);
        return Map(department);
    }

    public async Task<DepartmentDto> UpdateAsync(int id, DepartmentRequest request, CancellationToken ct)
    {
        var department = await RequireAsync(id, ct);
        await ApplyAsync(department, request, ct);
        await repository.SaveAsync(ct);
        return Map(department);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var department = await RequireAsync(id, ct);
        if (await repository.HasChildrenAsync(id, ct))
            throw new AppException(422, "Đơn vị còn đơn vị trực thuộc.");
        repository.Remove(department);
        await repository.SaveAsync(ct);
    }

    private async Task ApplyAsync(Department target, DepartmentRequest request, CancellationToken ct)
    {
        var code = request.Code.Trim().ToUpperInvariant();
        if (await repository.CodeExistsAsync(code, target.Id == 0 ? null : target.Id, ct))
            throw new AppException(409, "Mã đơn vị đã tồn tại.", "code");

        // Walk up the chain so a unit can never become its own ancestor.
        var seen = new HashSet<int>();
        for (var parentId = request.ParentId; parentId is int pid;)
        {
            if (pid == target.Id || !seen.Add(pid))
                throw new AppException(422, "Đơn vị cha tạo thành vòng lặp.", "parentId");
            var parent = await repository.FindAsync(pid, ct)
                ?? throw new AppException(422, "Không tìm thấy đơn vị cha.", "parentId");
            parentId = parent.ParentId;
        }

        target.Code = code;
        target.Name = request.Name.Trim();
        target.Type = request.Type;
        target.ParentId = request.ParentId;
    }

    private async Task<Department> RequireAsync(int id, CancellationToken ct) =>
        await repository.FindAsync(id, ct) ?? throw new AppException(404, "Không tìm thấy đơn vị.");

    private static DepartmentDto Map(Department d) => new(d.Id, d.Code, d.Name, d.Type, d.ParentId);
}
