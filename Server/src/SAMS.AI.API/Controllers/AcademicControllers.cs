using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAMS.AI.Application.Modules.Academic;
using SAMS.AI.Domain;

namespace SAMS.AI.API.Controllers;

[ApiController, Route("api/v1/courses"), Authorize]
public class CoursesController(CourseService service) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse> Search(CancellationToken ct, string? search = null, int page = 1, int pageSize = 20) =>
        ApiResponse.Ok(await service.SearchAsync(search, page, pageSize, ct));

    [HttpPost, Authorize(Permissions.CurriculumWrite)]
    public async Task<ApiResponse> Create(CourseRequest request, CancellationToken ct) =>
        ApiResponse.Ok(await service.SaveAsync(null, request, ct));

    [HttpPut("{id:int}"), Authorize(Permissions.CurriculumWrite)]
    public async Task<ApiResponse> Update(int id, CourseRequest request, CancellationToken ct) =>
        ApiResponse.Ok(await service.SaveAsync(id, request, ct));

    [HttpDelete("{id:int}"), Authorize(Permissions.CurriculumWrite)]
    public async Task<ApiResponse> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return ApiResponse.Ok();
    }
}

[ApiController, Route("api/v1/curriculums"), Authorize]
public class CurriculumsController(CurriculumService service) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse> Search(CancellationToken ct, int page = 1, int pageSize = 20) =>
        ApiResponse.Ok(await service.SearchAsync(page, pageSize, ct));

    [HttpPost, Authorize(Permissions.CurriculumWrite)]
    public async Task<ApiResponse> Create(CurriculumRequest request, CancellationToken ct) =>
        ApiResponse.Ok(await service.SaveAsync(null, request, ct));

    [HttpPut("{id:int}"), Authorize(Permissions.CurriculumWrite)]
    public async Task<ApiResponse> Update(int id, CurriculumRequest request, CancellationToken ct) =>
        ApiResponse.Ok(await service.SaveAsync(id, request, ct));

    [HttpPost("{id:int}/approve"), Authorize(Permissions.CurriculumWrite)]
    public async Task<ApiResponse> Approve(int id, CancellationToken ct) => ApiResponse.Ok(await service.ApproveAsync(id, ct));

    [HttpPost("{id:int}/new-version"), Authorize(Permissions.CurriculumWrite)]
    public async Task<ApiResponse> NewVersion(int id, CancellationToken ct) => ApiResponse.Ok(await service.NewVersionAsync(id, ct));

    [HttpDelete("{id:int}"), Authorize(Permissions.CurriculumWrite)]
    public async Task<ApiResponse> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return ApiResponse.Ok();
    }
}
