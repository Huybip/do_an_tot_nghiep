using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAMS.AI.Application.Modules.Accounts;
using SAMS.AI.Domain;

namespace SAMS.AI.API.Controllers;

[ApiController, Route("api/v1/users"), Authorize(Permissions.UsersManage)]
public class UsersController(AccountService service) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse> Search(CancellationToken ct, string? search = null, int page = 1, int pageSize = 20) =>
        ApiResponse.Ok(await service.SearchAsync(search, page, pageSize, ct));

    [HttpPost]
    public async Task<ApiResponse> Create(CreateUserRequest request, CancellationToken ct) =>
        ApiResponse.Ok(await service.CreateAsync(request, ct));

    [HttpPut("{id:int}")]
    public async Task<ApiResponse> Update(int id, UpdateUserRequest request, CancellationToken ct) =>
        ApiResponse.Ok(await service.UpdateAsync(id, request, ct));

    [HttpPost("{id:int}/reset-password")]
    public async Task<ApiResponse> ResetPassword(int id, ResetPasswordRequest request, CancellationToken ct)
    {
        await service.ResetPasswordAsync(id, request, ct);
        return ApiResponse.Ok();
    }
}

[ApiController, Authorize(Permissions.UsersManage)]
public class RolesController(AccountService service) : ControllerBase
{
    [HttpGet("api/v1/roles")]
    public async Task<ApiResponse> Roles(CancellationToken ct) => ApiResponse.Ok(await service.GetRolesAsync(ct));

    [HttpGet("api/v1/permissions")]
    public async Task<ApiResponse> ListPermissions(CancellationToken ct) => ApiResponse.Ok(await service.GetPermissionsAsync(ct));

    [HttpPut("api/v1/roles/{id:int}/permissions")]
    public async Task<ApiResponse> SetPermissions(int id, SetPermissionsRequest request, CancellationToken ct)
    {
        await service.SetRolePermissionsAsync(id, request, ct);
        return ApiResponse.Ok();
    }
}
