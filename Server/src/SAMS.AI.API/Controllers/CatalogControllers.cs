using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAMS.AI.Application.Modules.Catalogs;
using SAMS.AI.Domain;

namespace SAMS.AI.API.Controllers;

[ApiController, Authorize]
public abstract class CatalogController<T, TRequest>(CatalogService<T, TRequest> service) : ControllerBase
    where T : CodedEntity, new() where TRequest : CatalogRequest
{
    [HttpGet]
    public async Task<ApiResponse> Search(CancellationToken ct, string? search = null, int page = 1, int pageSize = 20) =>
        ApiResponse.Ok(await service.SearchAsync(search, page, pageSize, ct));

    [HttpGet("{id:int}")]
    public async Task<ApiResponse> Get(int id, CancellationToken ct) => ApiResponse.Ok(await service.GetAsync(id, ct));

    [HttpPost, Authorize(Permissions.OrgWrite)]
    public async Task<ApiResponse> Create(TRequest request, CancellationToken ct) =>
        ApiResponse.Ok(await service.SaveAsync(null, request, ct));

    [HttpPut("{id:int}"), Authorize(Permissions.OrgWrite)]
    public async Task<ApiResponse> Update(int id, TRequest request, CancellationToken ct) =>
        ApiResponse.Ok(await service.SaveAsync(id, request, ct));

    [HttpDelete("{id:int}"), Authorize(Permissions.OrgWrite)]
    public async Task<ApiResponse> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return ApiResponse.Ok();
    }
}

[Route("api/v1/education-levels")]
public class EducationLevelsController(CatalogService<EducationLevel, CatalogRequest> s) : CatalogController<EducationLevel, CatalogRequest>(s);

[Route("api/v1/training-types")]
public class TrainingTypesController(CatalogService<TrainingType, CatalogRequest> s) : CatalogController<TrainingType, CatalogRequest>(s);

[Route("api/v1/delivery-modes")]
public class DeliveryModesController(CatalogService<DeliveryMode, CatalogRequest> s) : CatalogController<DeliveryMode, CatalogRequest>(s);

[Route("api/v1/majors")]
public class MajorsController(MajorService s) : CatalogController<Major, MajorRequest>(s);

[Route("api/v1/cohorts")]
public class CohortsController(CohortService s) : CatalogController<Cohort, CohortRequest>(s);

[Route("api/v1/semesters")]
public class SemestersController(SemesterService s) : CatalogController<Semester, SemesterRequest>(s);
