using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAMS.AI.Application.Modules.Catalogs;
using SAMS.AI.Application.Modules.Facilities;
using SAMS.AI.Application.Modules.Planning;
using SAMS.AI.Domain;

namespace SAMS.AI.API.Controllers;

[Route("api/v1/room-types")]
public class RoomTypesController(CatalogService<RoomType, CatalogRequest> s) : CatalogController<RoomType, CatalogRequest>(s);

[ApiController, Route("api/v1/rooms"), Authorize]
public class RoomsController(RoomService service) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse> Search(CancellationToken ct, string? search = null, int? roomTypeId = null, RoomStatus? status = null,
        int page = 1, int pageSize = 20) => ApiResponse.Ok(await service.SearchAsync(search, roomTypeId, status, page, pageSize, ct));

    [HttpPost, Authorize(Permissions.FacilityWrite)]
    public async Task<ApiResponse> Create(RoomRequest request, CancellationToken ct) => ApiResponse.Ok(await service.SaveAsync(null, request, ct));

    [HttpPut("{id:int}"), Authorize(Permissions.FacilityWrite)]
    public async Task<ApiResponse> Update(int id, RoomRequest request, CancellationToken ct) => ApiResponse.Ok(await service.SaveAsync(id, request, ct));

    [HttpDelete("{id:int}"), Authorize(Permissions.FacilityWrite)]
    public async Task<ApiResponse> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return ApiResponse.Ok();
    }
}

[ApiController, Route("api/v1/course-sections"), Authorize]
public class CourseSectionsController(SectionService service) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse> Search(CancellationToken ct, string? search = null, int? semesterId = null, SectionStatus? status = null,
        int page = 1, int pageSize = 20) => ApiResponse.Ok(await service.SearchAsync(search, semesterId, status, page, pageSize, ct));

    [HttpPost, Authorize(Permissions.PlanningWrite)]
    public async Task<ApiResponse> Create(CourseSectionRequest request, CancellationToken ct) => ApiResponse.Ok(await service.SaveAsync(null, request, ct));

    [HttpPut("{id:int}"), Authorize(Permissions.PlanningWrite)]
    public async Task<ApiResponse> Update(int id, CourseSectionRequest request, CancellationToken ct) => ApiResponse.Ok(await service.SaveAsync(id, request, ct));

    [HttpPost("{id:int}/status"), Authorize(Permissions.PlanningWrite)]
    public async Task<ApiResponse> SetStatus(int id, SetSectionStatusRequest request, CancellationToken ct) => ApiResponse.Ok(await service.SetStatusAsync(id, request, ct));

    [HttpDelete("{id:int}"), Authorize(Permissions.PlanningWrite)]
    public async Task<ApiResponse> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return ApiResponse.Ok();
    }
}

[ApiController, Route("api/v1/teaching-plans"), Authorize]
public class TeachingPlansController(TeachingPlanService service) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse> Search(CancellationToken ct, int? semesterId = null, int page = 1, int pageSize = 20) =>
        ApiResponse.Ok(await service.SearchAsync(semesterId, page, pageSize, ct));

    [HttpPost, Authorize(Permissions.PlanningWrite)]
    public async Task<ApiResponse> Create(TeachingPlanRequest request, CancellationToken ct) => ApiResponse.Ok(await service.SaveAsync(null, request, ct));

    [HttpPut("{id:int}"), Authorize(Permissions.PlanningWrite)]
    public async Task<ApiResponse> Update(int id, TeachingPlanRequest request, CancellationToken ct) => ApiResponse.Ok(await service.SaveAsync(id, request, ct));

    [HttpDelete("{id:int}"), Authorize(Permissions.PlanningWrite)]
    public async Task<ApiResponse> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return ApiResponse.Ok();
    }
}
