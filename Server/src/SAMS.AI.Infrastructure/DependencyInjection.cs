using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SAMS.AI.Application;
using SAMS.AI.Application.Modules.Academic;
using SAMS.AI.Application.Modules.Accounts;
using SAMS.AI.Application.Modules.Catalogs;
using SAMS.AI.Application.Modules.Facilities;
using SAMS.AI.Application.Modules.Planning;
using SAMS.AI.Application.Modules.Registration;
using SAMS.AI.Application.Modules.People;
using SAMS.AI.Application.Modules.Timetables;
using SAMS.AI.Domain;
using SAMS.AI.Infrastructure.Persistence;

namespace SAMS.AI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(o => o.UseSqlServer(configuration.GetConnectionString("Default")));
        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<ICourseRepository, CourseRepository>();
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<IRoomRepository, RoomRepository>();
        services.AddScoped<IPeriodRepository, PeriodRepository>();
        services.AddScoped<ITimetableRepository, TimetableRepository>();
        services.AddScoped<IAuditLog, AuditLogService>();
        services.AddScoped<ISectionRepository, SectionRepository>();
        services.AddScoped<ITeachingPlanRepository, TeachingPlanRepository>();
        services.AddScoped<IRegistrationRepository, RegistrationRepository>();
        services.AddScoped<ILecturerRepository, LecturerRepository>();
        services.AddScoped<ICurriculumRepository, CurriculumRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddSingleton<IPasswordService, PasswordService>();
        services.AddSingleton<ITokenService, TokenService>();
        return services;
    }
}

public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<User> _hasher = new();
    public string Hash(User user, string password) => _hasher.HashPassword(user, password);
    public bool Verify(User user, string password) =>
        _hasher.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Failed;
}

public class TokenService(IConfiguration configuration) : ITokenService
{
    public (string Token, DateTime ExpiresAt) Create(User user, IEnumerable<string> permissions)
    {
        var expires = DateTime.UtcNow.AddMinutes(15);
        var claims = permissions.Select(p => new Claim("permission", p))
            .Append(new Claim("sub", user.Id.ToString()))
            .Append(new Claim("name", user.UserName));
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:SigningKey"]!));
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = "sams-ai",
            Audience = "sams-ai",
            Subject = new ClaimsIdentity(claims),
            Expires = expires,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        });
        return (token, expires);
    }
}
