using Microsoft.EntityFrameworkCore;
using SAMS.AI.Application;
using SAMS.AI.Domain;

namespace SAMS.AI.Infrastructure.Persistence;

public static class Seed
{
    public static async Task RunAsync(AppDbContext db, IPasswordService passwords, string adminPassword)
    {
        if (!await db.Users.AnyAsync()) await CreateInitialAsync(db, passwords, adminPassword);
        await EnsurePermissionsAsync(db);
    }

    private static async Task CreateInitialAsync(AppDbContext db, IPasswordService passwords, string adminPassword)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        var permission = new Permission { Code = Permissions.OrgWrite, Name = "Sửa danh mục tổ chức" };
        var admin = new Role { Code = RoleCodes.Admin, Name = "Quản trị hệ thống" };
        var staff = new Role { Code = "AcademicStaff", Name = "Phòng đào tạo" };
        var user = new User { UserName = "admin" };
        user.PasswordHash = passwords.Hash(user, adminPassword);
        db.AddRange(permission, admin, staff, user);
        await db.SaveChangesAsync();

        db.AddRange(
            new RolePermission { RoleId = admin.Id, PermissionId = permission.Id },
            new RolePermission { RoleId = staff.Id, PermissionId = permission.Id },
            new UserRole { UserId = user.Id, RoleId = admin.Id });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private static readonly (string Code, string Name, string[] Roles)[] Required =
    [
        (Permissions.UsersManage, "Quản lý tài khoản và vai trò", [RoleCodes.Admin]),
        (Permissions.CurriculumWrite, "Sửa học phần và chương trình đào tạo", [RoleCodes.Admin, "AcademicStaff"]),
        (Permissions.PeopleRead, "Xem hồ sơ người học và giảng viên", [RoleCodes.Admin, "AcademicStaff"]),
        (Permissions.FacilityWrite, "Sửa phòng học và thiết bị", [RoleCodes.Admin, "AcademicStaff"]),
        (Permissions.PlanningWrite, "Sửa lớp học phần và kế hoạch giảng dạy", [RoleCodes.Admin, "AcademicStaff"]),
        (Permissions.RegistrationWrite, "Cấu hình đợt đăng ký học phần", [RoleCodes.Admin, "AcademicStaff"]),
        (Permissions.TimetableWrite, "Soạn thời khóa biểu", [RoleCodes.Admin, "AcademicStaff"]),
        (Permissions.TimetableApprove, "Duyệt và công bố thời khóa biểu", [RoleCodes.Admin]),
        (Permissions.PeopleWrite, "Sửa hồ sơ người học và giảng viên", [RoleCodes.Admin, "AcademicStaff"]),
    ];

    // Runs on every start so databases created earlier also get new permissions.
    // Admin always keeps them; other roles get a permission only when it is first created, so later edits in the UI stick.
    private static async Task EnsurePermissionsAsync(AppDbContext db)
    {
        if (!await db.Roles.AnyAsync(x => x.Code == "Student"))
        {
            db.Roles.Add(new Role { Code = "Student", Name = "Người học" });
            await db.SaveChangesAsync();
        }
        foreach (var (code, name, roles) in Required)
        {
            var permission = await db.Permissions.FirstOrDefaultAsync(x => x.Code == code);
            var created = permission is null;
            if (permission is null)
            {
                permission = new Permission { Code = code, Name = name };
                db.Permissions.Add(permission);
                await db.SaveChangesAsync();
            }
            foreach (var roleCode in roles.Where(r => created || r == RoleCodes.Admin))
            {
                var role = await db.Roles.FirstOrDefaultAsync(x => x.Code == roleCode);
                if (role is not null && !await db.RolePermissions.AnyAsync(x => x.RoleId == role.Id && x.PermissionId == permission.Id))
                {
                    db.RolePermissions.Add(new RolePermission { RoleId = role.Id, PermissionId = permission.Id });
                    await db.SaveChangesAsync();
                }
            }
        }
    }
}
