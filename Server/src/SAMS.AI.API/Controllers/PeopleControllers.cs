using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAMS.AI.Application.Modules.People;
using SAMS.AI.Domain;

namespace SAMS.AI.API.Controllers;

[Route("api/v1/classes")]
public class ClassesController(ClassService s) : CatalogController<AdministrativeClass, ClassRequest>(s);

// Personal data: reading needs its own permission, not just a login.
[ApiController, Route("api/v1/students"), Authorize(Permissions.PeopleRead)]
public class StudentsController(StudentService service) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse> Search(CancellationToken ct, string? search = null, StudentStatus? status = null, int? classId = null,
        int page = 1, int pageSize = 20) => ApiResponse.Ok(await service.SearchAsync(search, status, classId, page, pageSize, ct));

    [HttpGet("linkable-users"), Authorize(Permissions.PeopleWrite)]
    public async Task<ApiResponse> LinkableUsers(CancellationToken ct, string? search = null, int? includeUserId = null) =>
        ApiResponse.Ok(await service.SearchLinkableUsersAsync(search, includeUserId, ct));

    [HttpPost, Authorize(Permissions.PeopleWrite)]
    public async Task<ApiResponse> Create(StudentRequest request, CancellationToken ct) => ApiResponse.Ok(await service.SaveAsync(null, request, ct));

    [HttpPut("{id:int}"), Authorize(Permissions.PeopleWrite)]
    public async Task<ApiResponse> Update(int id, StudentRequest request, CancellationToken ct) => ApiResponse.Ok(await service.SaveAsync(id, request, ct));

    [HttpDelete("{id:int}"), Authorize(Permissions.PeopleWrite)]
    public async Task<ApiResponse> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return ApiResponse.Ok();
    }
}

[ApiController, Route("api/v1/lecturers"), Authorize(Permissions.PeopleRead)]
public class LecturersController(LecturerService service) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse> Search(CancellationToken ct, string? search = null, int page = 1, int pageSize = 20) =>
        ApiResponse.Ok(await service.SearchAsync(search, page, pageSize, ct));

    [HttpPost, Authorize(Permissions.PeopleWrite)]
    public async Task<ApiResponse> Create(LecturerRequest request, CancellationToken ct) => ApiResponse.Ok(await service.SaveAsync(null, request, ct));

    [HttpPut("{id:int}"), Authorize(Permissions.PeopleWrite)]
    public async Task<ApiResponse> Update(int id, LecturerRequest request, CancellationToken ct) => ApiResponse.Ok(await service.SaveAsync(id, request, ct));

    [HttpDelete("{id:int}"), Authorize(Permissions.PeopleWrite)]
    public async Task<ApiResponse> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return ApiResponse.Ok();
    }
}
