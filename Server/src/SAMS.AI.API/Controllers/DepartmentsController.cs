using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAMS.AI.Application.Modules.Organization;
using SAMS.AI.Domain;

namespace SAMS.AI.API.Controllers;

[ApiController, Route("api/v1/departments"), Authorize]
public class DepartmentsController(DepartmentService service) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse> Search(CancellationToken ct, string? search = null, int page = 1, int pageSize = 20) =>
        ApiResponse.Ok(await service.SearchAsync(search, page, pageSize, ct));

    [HttpGet("{id:int}")]
    public async Task<ApiResponse> Get(int id, CancellationToken ct) => ApiResponse.Ok(await service.GetAsync(id, ct));

    [HttpPost, Authorize(Permissions.OrgWrite)]
    public async Task<ApiResponse> Create(DepartmentRequest request, CancellationToken ct) =>
        ApiResponse.Ok(await service.CreateAsync(request, ct));

    [HttpPut("{id:int}"), Authorize(Permissions.OrgWrite)]
    public async Task<ApiResponse> Update(int id, DepartmentRequest request, CancellationToken ct) =>
        ApiResponse.Ok(await service.UpdateAsync(id, request, ct));

    [HttpDelete("{id:int}"), Authorize(Permissions.OrgWrite)]
    public async Task<ApiResponse> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return ApiResponse.Ok();
    }
}
