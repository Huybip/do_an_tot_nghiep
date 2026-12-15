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
    [HttpPost]
    public async Task<ApiResponse> Create(RegisterCourseRequest request, CancellationToken ct) =>
        ApiResponse.Ok(await service.RegisterAsync(request.CourseSectionId, ct));

    [HttpDelete("{id:int}")]
    public async Task<ApiResponse> Cancel(int id, CancellationToken ct)
    {
        await service.CancelAsync(id, ct);
        return ApiResponse.Ok();
    }
}

public record RegisterCourseRequest(int CourseSectionId);
