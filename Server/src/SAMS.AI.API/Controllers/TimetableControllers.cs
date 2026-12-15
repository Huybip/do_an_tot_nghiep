using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAMS.AI.Application.Modules.Timetables;
using SAMS.AI.Domain;

namespace SAMS.AI.API.Controllers;

[ApiController, Route("api/v1/periods"), Authorize]
public class PeriodsController(PeriodService service) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse> Get(CancellationToken ct) => ApiResponse.Ok(await service.GetAsync(ct));

    [HttpPut, Authorize(Permissions.TimetableWrite)]
    public async Task<ApiResponse> Replace(List<PeriodDto> request, CancellationToken ct)
    {
        await service.ReplaceAsync(request, ct);
        return ApiResponse.Ok(await service.GetAsync(ct));
    }
}

[ApiController, Route("api/v1/timetables"), Authorize]
public class TimetablesController(TimetableService service) : ControllerBase
{
    // Drafts and approved versions are internal: everyone else sees the published version only.
    private bool Privileged => User.HasClaim("permission", Permissions.TimetableWrite) || User.HasClaim("permission", Permissions.TimetableApprove);

    [HttpGet]
    public async Task<ApiResponse> Search(CancellationToken ct, int? semesterId = null) => ApiResponse.Ok(await service.SearchAsync(semesterId, !Privileged, ct));

    [HttpGet("{id:int}")]
    public async Task<ApiResponse> Get(int id, CancellationToken ct) => ApiResponse.Ok(await service.GetAsync(id, !Privileged, ct));

    [HttpGet("{id:int}/history")]
    public async Task<IActionResult> History(int id, CancellationToken ct) =>
        Privileged ? Ok(ApiResponse.Ok(await service.HistoryAsync(id, ct))) : Forbid();

    [HttpPost, Authorize(Permissions.TimetableWrite)]
    public async Task<ApiResponse> Create(CreateTimetableRequest request, CancellationToken ct) => ApiResponse.Ok(await service.CreateAsync(request, ct));

    [HttpDelete("{id:int}"), Authorize(Permissions.TimetableWrite)]
    public async Task<ApiResponse> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return ApiResponse.Ok();
    }

    [HttpPost("{id:int}/entries"), Authorize(Permissions.TimetableWrite)]
    public async Task<ApiResponse> AddEntry(int id, EntryRequest request, CancellationToken ct) => ApiResponse.Ok(await service.SaveEntryAsync(id, null, request, ct));

    [HttpPut("{id:int}/entries/{entryId:int}"), Authorize(Permissions.TimetableWrite)]
    public async Task<ApiResponse> UpdateEntry(int id, int entryId, EntryRequest request, CancellationToken ct) => ApiResponse.Ok(await service.SaveEntryAsync(id, entryId, request, ct));

    [HttpDelete("{id:int}/entries/{entryId:int}"), Authorize(Permissions.TimetableWrite)]
    public async Task<ApiResponse> DeleteEntry(int id, int entryId, CancellationToken ct)
    {
        await service.DeleteEntryAsync(id, entryId, ct);
        return ApiResponse.Ok();
    }

    [HttpPost("{id:int}/approve"), Authorize(Permissions.TimetableApprove)]
    public async Task<ApiResponse> Approve(int id, CancellationToken ct) => ApiResponse.Ok(await service.ApproveAsync(id, ct));

    [HttpPost("{id:int}/reopen"), Authorize(Permissions.TimetableApprove)]
    public async Task<ApiResponse> Reopen(int id, CancellationToken ct) => ApiResponse.Ok(await service.ReopenAsync(id, ct));

    [HttpPost("{id:int}/publish"), Authorize(Permissions.TimetableApprove)]
    public async Task<ApiResponse> Publish(int id, CancellationToken ct) => ApiResponse.Ok(await service.PublishAsync(id, ct));
}
