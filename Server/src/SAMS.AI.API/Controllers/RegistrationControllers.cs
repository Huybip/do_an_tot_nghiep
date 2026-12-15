using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAMS.AI.Application.Modules.Registration;
using SAMS.AI.Domain;

namespace SAMS.AI.API.Controllers;

[ApiController, Route("api/v1/registration-periods"), Authorize(Permissions.RegistrationWrite)]
public class RegistrationPeriodsController(RegistrationService service) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse> Search(CancellationToken ct, int? semesterId = null, int page = 1, int pageSize = 20) =>
        ApiResponse.Ok(await service.SearchPeriodsAsync(semesterId, page, pageSize, ct));

    [HttpGet("{id:int}/statistics")]
    public async Task<ApiResponse> Statistics(int id, CancellationToken ct) =>
        ApiResponse.Ok(await service.GetPeriodStatisticsAsync(id, ct));

    [HttpPost]
    public async Task<ApiResponse> Create(RegistrationPeriodRequest request, CancellationToken ct) =>
        ApiResponse.Ok(await service.SavePeriodAsync(null, request, ct));

    [HttpPut("{id:int}")]
    public async Task<ApiResponse> Update(int id, RegistrationPeriodRequest request, CancellationToken ct) =>
        ApiResponse.Ok(await service.SavePeriodAsync(id, request, ct));

    [HttpDelete("{id:int}")]
    public async Task<ApiResponse> Delete(int id, CancellationToken ct)
    {
        await service.DeletePeriodAsync(id, ct);
        return ApiResponse.Ok();
    }
}

[ApiController, Route("api/v1/me"), Authorize]
public class MyRegistrationController(RegistrationService service) : ControllerBase
{
    [HttpGet("registration-context")]
    public async Task<ApiResponse> Context(CancellationToken ct, int? periodId = null) =>
        ApiResponse.Ok(await service.GetMyContextAsync(periodId, ct));

    [HttpGet("available-sections")]
    public async Task<ApiResponse> AvailableSections(CancellationToken ct) =>
        ApiResponse.Ok(await service.GetAvailableSectionsAsync(ct));

    [HttpGet("registrations")]
    public async Task<ApiResponse> Registrations(CancellationToken ct) =>
        ApiResponse.Ok(await service.GetMyRegistrationsAsync(ct));
}

[ApiController, Route("api/v1/course-registrations"), Authorize]
public class CourseRegistrationsController(RegistrationService service) : ControllerBase
{
    [HttpGet, Authorize(Permissions.RegistrationWrite)]
    public async Task<ApiResponse> Search(CancellationToken ct, int? semesterId = null, int? registrationPeriodId = null,
        int? courseSectionId = null, RegistrationStatus? status = null, string? search = null, int page = 1, int pageSize = 20) =>
        ApiResponse.Ok(await service.SearchStaffRegistrationsAsync(semesterId, registrationPeriodId, courseSectionId, status, search, page, pageSize, ct));

    [HttpPost]
    public async Task<ApiResponse> Create(RegisterCourseRequest request, CancellationToken ct) =>
        ApiResponse.Ok(await service.RegisterAsync(request.CourseSectionId, request.PeriodId, ct));

    [HttpPost("{id:int}/switch")]
    public async Task<ApiResponse> Switch(int id, RegisterCourseRequest request, CancellationToken ct) =>
        ApiResponse.Ok(await service.SwitchAsync(id, request.CourseSectionId, ct));

    [HttpDelete("{id:int}")]
    public async Task<ApiResponse> Cancel(int id, CancellationToken ct)
    {
        await service.CancelAsync(id, ct);
        return ApiResponse.Ok();
    }
}

[ApiController, Route("api/v1/course-sections/{sectionId:int}/results"), Authorize(Permissions.RegistrationWrite)]
public class SectionResultsController(RegistrationService service) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse> Get(int sectionId, CancellationToken ct) =>
        ApiResponse.Ok(await service.GetSectionResultsAsync(sectionId, ct));

    [HttpPut]
    public async Task<ApiResponse> Save(int sectionId, SaveSectionResultsRequest request, CancellationToken ct) =>
        ApiResponse.Ok(await service.SaveSectionResultsAsync(sectionId, request, ct));

    [HttpPost("publish")]
    public async Task<ApiResponse> Publish(int sectionId, CancellationToken ct) =>
        ApiResponse.Ok(await service.PublishSectionResultsAsync(sectionId, ct));
}

public record RegisterCourseRequest(int CourseSectionId, int? PeriodId = null);
