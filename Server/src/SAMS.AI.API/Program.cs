using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SAMS.AI.API;
using SAMS.AI.Application;
using SAMS.AI.Application.Modules.Academic;
using SAMS.AI.Application.Modules.Accounts;
using SAMS.AI.Application.Modules.Auth;
using SAMS.AI.Application.Modules.People;
using SAMS.AI.Application.Modules.Timetables;
using SAMS.AI.Application.Modules.Catalogs;
using SAMS.AI.Application.Modules.Facilities;
using SAMS.AI.Application.Modules.Planning;
using SAMS.AI.Application.Modules.Registration;
using SAMS.AI.Application.Modules.Organization;
using SAMS.AI.Domain;
using SAMS.AI.Infrastructure;
using SAMS.AI.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
if (builder.Environment.IsDevelopment())
    builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true);

var signingKey = builder.Configuration["Jwt:SigningKey"];
if (signingKey is null || Encoding.UTF8.GetByteCount(signingKey) < 32)
    throw new InvalidOperationException("Jwt:SigningKey must be at least 32 bytes. Run setup.ps1.");

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<DepartmentService>();
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<CohortService>();
builder.Services.AddScoped<CourseService>();
builder.Services.AddScoped<CurriculumService>();
builder.Services.AddScoped<ClassService>();
builder.Services.AddScoped<StudentService>();
builder.Services.AddScoped<LecturerService>();
builder.Services.AddScoped<RoomService>();
builder.Services.AddScoped<SectionService>();
builder.Services.AddScoped<TeachingPlanService>();
builder.Services.AddScoped<RegistrationService>();
builder.Services.AddScoped<PeriodService>();
builder.Services.AddScoped<TimetableService>();
builder.Services.AddScoped(typeof(CatalogService<,>));
builder.Services.AddScoped<MajorService>();
builder.Services.AddScoped<SemesterService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddHealthChecks();

builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
    options.InvalidModelStateResponseFactory = context => new BadRequestObjectResult(
        ApiResponse.Fail("Dữ liệu không hợp lệ.", context.ModelState
            .SelectMany(m => m.Value!.Errors.Select(e => new ApiError(m.Key, e.ErrorMessage))).ToArray())));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.MapInboundClaims = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = "sams-ai",
        ValidAudience = "sams-ai",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
        ClockSkew = TimeSpan.FromSeconds(30)
    };
});
builder.Services.AddAuthorization(options =>
{
    foreach (var permission in new[] { Permissions.OrgWrite, Permissions.UsersManage, Permissions.CurriculumWrite, Permissions.PeopleRead, Permissions.PeopleWrite, Permissions.FacilityWrite, Permissions.PlanningWrite, Permissions.RegistrationWrite, Permissions.TimetableWrite, Permissions.TimetableApprove })
        options.AddPolicy(permission, p => p.RequireClaim("permission", permission));
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("auth", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
});

var app = builder.Build();

app.UseExceptionHandler(handler => handler.Run(async context =>
{
    var error = context.Features.Get<IExceptionHandlerFeature>()?.Error;
    var (status, message, field) = error switch
    {
        AppException e => (e.Status, e.Message, e.Field),
        DbUpdateException => (409, "Dữ liệu bị trùng hoặc đã thay đổi.", null),
        _ => (500, "Đã xảy ra lỗi.", (string?)null)
    };
    context.Response.StatusCode = status;
    await context.Response.WriteAsJsonAsync(ApiResponse.Fail(message, new ApiError(field, message)));
}));

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

if (app.Environment.IsDevelopment() && app.Configuration["Seed:AdminPassword"] is { Length: >= 8 } adminPassword)
{
    using var scope = app.Services.CreateScope();
    await Seed.RunAsync(
        scope.ServiceProvider.GetRequiredService<AppDbContext>(),
        scope.ServiceProvider.GetRequiredService<IPasswordService>(),
        adminPassword);
}

app.Run();
