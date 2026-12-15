using System.Data;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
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

namespace SAMS.AI.Infrastructure.Persistence;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<User?> FindByNameAsync(string userName, CancellationToken ct) =>
        db.Users.FirstOrDefaultAsync(x => x.UserName == userName || x.Email == userName, ct);

    public Task<User?> FindByIdAsync(int id, CancellationToken ct) => db.Users.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<List<string>> GetPermissionsAsync(int userId, CancellationToken ct) =>
        (from ur in db.UserRoles
         join rp in db.RolePermissions on ur.RoleId equals rp.RoleId
         join p in db.Permissions on rp.PermissionId equals p.Id
         where ur.UserId == userId
         select p.Code).Distinct().ToListAsync(ct);

    public Task<RefreshToken?> FindTokenAsync(string hash, CancellationToken ct) =>
        db.RefreshTokens.AsNoTracking().FirstOrDefaultAsync(x => x.TokenHash == hash, ct);

    public async Task AddTokenAsync(RefreshToken token, CancellationToken ct)
    {
        db.RefreshTokens.Add(token);
        await db.SaveChangesAsync(ct);
    }

    // Single UPDATE so two concurrent refreshes cannot both succeed.
    public async Task<bool> TryRevokeAsync(int tokenId, CancellationToken ct) =>
        await db.RefreshTokens.Where(x => x.Id == tokenId && x.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.RevokedAt, DateTime.UtcNow), ct) == 1;

    public Task RevokeAllAsync(int userId, CancellationToken ct) =>
        db.RefreshTokens.Where(x => x.UserId == userId && x.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.RevokedAt, DateTime.UtcNow), ct);
}

public class AccountRepository(AppDbContext db) : IAccountRepository
{
    public async Task<(List<User> Items, int Total)> SearchAsync(string? search, int page, int pageSize, CancellationToken ct)
    {
        var query = db.Users.AsNoTracking();
        if (!string.IsNullOrEmpty(search))
            query = query.Where(x => x.UserName.Contains(search) || (x.Email != null && x.Email.Contains(search)));
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(x => x.UserName).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public Task<User?> FindAsync(int id, CancellationToken ct) => db.Users.FirstOrDefaultAsync(x => x.Id == id, ct);
    public Task<bool> UserNameExistsAsync(string userName, int? exceptId, CancellationToken ct) =>
        db.Users.AnyAsync(x => x.UserName == userName && x.Id != exceptId, ct);
    public Task<bool> EmailExistsAsync(string email, int? exceptId, CancellationToken ct) =>
        db.Users.AnyAsync(x => x.Email == email && x.Id != exceptId, ct);
    public void Add(User user) => db.Users.Add(user);

    public async Task<Dictionary<int, List<RoleAssignment>>> GetAssignmentsAsync(IReadOnlyCollection<int> userIds, CancellationToken ct)
    {
        var rows = await db.UserRoles.AsNoTracking().Where(x => userIds.Contains(x.UserId)).ToListAsync(ct);
        return rows.GroupBy(x => x.UserId).ToDictionary(g => g.Key, g => g.Select(x => new RoleAssignment(x.RoleId, x.DepartmentId)).ToList());
    }

    public async Task SetAssignmentsAsync(int userId, IReadOnlyCollection<RoleAssignment> assignments, CancellationToken ct)
    {
        var existing = await db.UserRoles.Where(x => x.UserId == userId).ToListAsync(ct);
        foreach (var row in existing.Where(x => !assignments.Contains(new RoleAssignment(x.RoleId, x.DepartmentId)))) db.UserRoles.Remove(row);
        foreach (var a in assignments.Where(a => !existing.Any(x => x.RoleId == a.RoleId && x.DepartmentId == a.DepartmentId)))
            db.UserRoles.Add(new UserRole { UserId = userId, RoleId = a.RoleId, DepartmentId = a.DepartmentId });
    }

    public Task<int> CountRolesAsync(IReadOnlyCollection<int> roleIds, CancellationToken ct) =>
        db.Roles.CountAsync(x => roleIds.Contains(x.Id), ct);

    public async Task<List<RoleDto>> GetRolesAsync(CancellationToken ct)
    {
        var roles = await db.Roles.AsNoTracking().OrderBy(x => x.Code).ToListAsync(ct);
        var links = await db.RolePermissions.AsNoTracking().ToListAsync(ct);
        return roles.Select(r => new RoleDto(r.Id, r.Code, r.Name,
            links.Where(l => l.RoleId == r.Id).Select(l => l.PermissionId).ToList())).ToList();
    }

    public Task<Role?> GetRoleAsync(int id, CancellationToken ct) => db.Roles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<List<PermissionDto>> GetPermissionsAsync(CancellationToken ct) =>
        db.Permissions.AsNoTracking().OrderBy(x => x.Code).Select(x => new PermissionDto(x.Id, x.Code, x.Name)).ToListAsync(ct);

    public async Task SetRolePermissionsAsync(int roleId, IReadOnlyCollection<int> permissionIds, CancellationToken ct)
    {
        var existing = await db.RolePermissions.Where(x => x.RoleId == roleId).ToListAsync(ct);
        foreach (var row in existing.Where(x => !permissionIds.Contains(x.PermissionId))) db.RolePermissions.Remove(row);
        foreach (var id in permissionIds.Where(id => !existing.Any(x => x.PermissionId == id)))
            db.RolePermissions.Add(new RolePermission { RoleId = roleId, PermissionId = id });
    }

    public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}

public class CourseRepository(AppDbContext db) : ICourseRepository
{
    public async Task<(List<Course> Items, int Total)> SearchAsync(string? search, int page, int pageSize, CancellationToken ct)
    {
        var query = db.Set<Course>().AsNoTracking();
        if (!string.IsNullOrEmpty(search)) query = query.Where(x => x.Code.Contains(search) || x.Name.Contains(search));
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(x => x.Code).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public Task<Course?> FindAsync(int id, CancellationToken ct) => db.Set<Course>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public Task<bool> CodeExistsAsync(string code, int? exceptId, CancellationToken ct) =>
        db.Set<Course>().AnyAsync(x => x.Code == code && x.Id != exceptId, ct);
    public Task<Dictionary<int, decimal>> GetCreditsAsync(IReadOnlyCollection<int> ids, CancellationToken ct) =>
        db.Set<Course>().AsNoTracking().Where(x => ids.Contains(x.Id)).ToDictionaryAsync(x => x.Id, x => x.Credits, ct);

    public async Task<Dictionary<int, List<PrerequisiteDto>>> GetPrerequisitesAsync(IReadOnlyCollection<int> courseIds, CancellationToken ct)
    {
        var rows = await db.Set<CoursePrerequisite>().AsNoTracking().Where(x => courseIds.Contains(x.CourseId)).ToListAsync(ct);
        return rows.GroupBy(x => x.CourseId).ToDictionary(g => g.Key, g => g.Select(x => new PrerequisiteDto(x.RequiredCourseId, x.Type)).ToList());
    }

    public Task<List<PrerequisiteEdge>> GetEdgesAsync(CancellationToken ct) =>
        db.Set<CoursePrerequisite>().AsNoTracking().Select(x => new PrerequisiteEdge(x.CourseId, x.RequiredCourseId, x.Type)).ToListAsync(ct);

    public async Task SetPrerequisitesAsync(int courseId, IReadOnlyCollection<PrerequisiteDto> items, CancellationToken ct)
    {
        var existing = await db.Set<CoursePrerequisite>().Where(x => x.CourseId == courseId).ToListAsync(ct);
        foreach (var row in existing.Where(x => !items.Contains(new PrerequisiteDto(x.RequiredCourseId, x.Type)))) db.Remove(row);
        foreach (var item in items.Where(i => !existing.Any(x => x.RequiredCourseId == i.RequiredCourseId && x.Type == i.Type)))
            db.Add(new CoursePrerequisite { CourseId = courseId, RequiredCourseId = item.RequiredCourseId, Type = item.Type });
    }

    public async Task<bool> IsUsedAsync(int courseId, CancellationToken ct) =>
        await db.Set<CurriculumCourse>().AnyAsync(x => x.CourseId == courseId, ct)
        || await db.Set<CoursePrerequisite>().AnyAsync(x => x.RequiredCourseId == courseId, ct)
        || await db.Set<LecturerCourse>().AnyAsync(x => x.CourseId == courseId, ct)
        || await db.Set<CourseSection>().AnyAsync(x => x.CourseId == courseId, ct)
        || await db.Set<TeachingPlan>().AnyAsync(x => x.CourseId == courseId, ct);

    public void Add(Course course) => db.Set<Course>().Add(course);
    public void Remove(Course course) => db.Set<Course>().Remove(course);
    public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}

public class CurriculumRepository(AppDbContext db) : ICurriculumRepository
{
    public async Task<(List<Curriculum> Items, int Total)> SearchAsync(int page, int pageSize, CancellationToken ct)
    {
        var query = db.Set<Curriculum>().AsNoTracking();
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(x => x.MajorId).ThenBy(x => x.CohortId).ThenByDescending(x => x.Version)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public Task<Curriculum?> FindAsync(int id, CancellationToken ct) => db.Set<Curriculum>().FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<bool> ExistsAsync(int majorId, int cohortId, int levelId, int typeId, int version, int? exceptId, CancellationToken ct) =>
        db.Set<Curriculum>().AnyAsync(x => x.MajorId == majorId && x.CohortId == cohortId && x.EducationLevelId == levelId
            && x.TrainingTypeId == typeId && x.Version == version && x.Id != exceptId, ct);

    public async Task<int> NextVersionAsync(int majorId, int cohortId, int levelId, int typeId, CancellationToken ct) =>
        (await db.Set<Curriculum>().Where(x => x.MajorId == majorId && x.CohortId == cohortId && x.EducationLevelId == levelId && x.TrainingTypeId == typeId)
            .Select(x => (int?)x.Version).MaxAsync(ct) ?? 0) + 1;

    public async Task<Dictionary<int, List<CurriculumCourseDto>>> GetCoursesAsync(IReadOnlyCollection<int> ids, CancellationToken ct)
    {
        var rows = await db.Set<CurriculumCourse>().AsNoTracking().Where(x => ids.Contains(x.CurriculumId)).ToListAsync(ct);
        return rows.GroupBy(x => x.CurriculumId).ToDictionary(g => g.Key,
            g => g.Select(x => new CurriculumCourseDto(x.CourseId, x.IsRequired, x.ElectiveGroup, x.SuggestedTerm)).ToList());
    }

    public async Task SetCoursesAsync(int curriculumId, IReadOnlyCollection<CurriculumCourseDto> items, CancellationToken ct)
    {
        var existing = await db.Set<CurriculumCourse>().Where(x => x.CurriculumId == curriculumId).ToListAsync(ct);
        foreach (var row in existing.Where(x => items.All(i => i.CourseId != x.CourseId))) db.Remove(row);
        foreach (var item in items)
        {
            var row = existing.Find(x => x.CourseId == item.CourseId);
            if (row is null) { row = new CurriculumCourse { CurriculumId = curriculumId, CourseId = item.CourseId }; db.Add(row); }
            row.IsRequired = item.IsRequired;
            row.ElectiveGroup = item.ElectiveGroup;
            row.SuggestedTerm = item.SuggestedTerm;
        }
    }

    public void Add(Curriculum curriculum) => db.Set<Curriculum>().Add(curriculum);
    public void Remove(Curriculum curriculum) => db.Set<Curriculum>().Remove(curriculum);
    public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}

public class StudentRepository(AppDbContext db) : IStudentRepository
{
    public async Task<(List<Student> Items, int Total)> SearchAsync(string? search, StudentStatus? status, int? classId, int page, int pageSize, CancellationToken ct)
    {
        var query = db.Set<Student>().AsNoTracking();
        if (!string.IsNullOrEmpty(search)) query = query.Where(x => x.StudentCode.Contains(search) || x.FullName.Contains(search));
        if (status is not null) query = query.Where(x => x.Status == status);
        if (classId is not null) query = query.Where(x => x.ClassId == classId);
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(x => x.StudentCode).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public Task<Student?> FindAsync(int id, CancellationToken ct) => db.Set<Student>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public Task<bool> CodeExistsAsync(string code, int? exceptId, CancellationToken ct) =>
        db.Set<Student>().AnyAsync(x => x.StudentCode == code && x.Id != exceptId, ct);
    public Task<bool> UserExistsAsync(int userId, CancellationToken ct) => db.Users.AnyAsync(x => x.Id == userId, ct);
    public Task<bool> UserIdExistsAsync(int userId, int? exceptId, CancellationToken ct) =>
        db.Set<Student>().AnyAsync(x => x.UserId == userId && x.Id != exceptId, ct);
    public Task<List<LinkableUserDto>> SearchLinkableUsersAsync(string? search, int? includeUserId, CancellationToken ct)
    {
        var linked = db.Set<Student>().Where(x => x.UserId != null && x.UserId != includeUserId).Select(x => x.UserId!.Value);
        var query = db.Users.AsNoTracking().Where(x => (x.IsActive || x.Id == includeUserId) && !linked.Contains(x.Id));
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.UserName.Contains(term));
        }
        return query.OrderBy(x => x.UserName).Take(50).Select(x => new LinkableUserDto(x.Id, x.UserName)).ToListAsync(ct);
    }
    public void Add(Student student) => db.Set<Student>().Add(student);
    public void Remove(Student student) => db.Set<Student>().Remove(student);
    public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}

public class LecturerRepository(AppDbContext db) : ILecturerRepository
{
    public async Task<(List<Lecturer> Items, int Total)> SearchAsync(string? search, int page, int pageSize, CancellationToken ct)
    {
        var query = db.Set<Lecturer>().AsNoTracking();
        if (!string.IsNullOrEmpty(search)) query = query.Where(x => x.LecturerCode.Contains(search) || x.FullName.Contains(search));
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(x => x.LecturerCode).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public Task<Lecturer?> FindAsync(int id, CancellationToken ct) => db.Set<Lecturer>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public Task<bool> CodeExistsAsync(string code, int? exceptId, CancellationToken ct) =>
        db.Set<Lecturer>().AnyAsync(x => x.LecturerCode == code && x.Id != exceptId, ct);
    public Task<bool> IsAssignedAsync(int id, CancellationToken ct) => db.Set<CourseSection>().AnyAsync(x => x.LecturerId == id, ct);

    public async Task<Dictionary<int, List<int>>> GetCourseIdsAsync(IReadOnlyCollection<int> lecturerIds, CancellationToken ct)
    {
        var rows = await db.Set<LecturerCourse>().AsNoTracking().Where(x => lecturerIds.Contains(x.LecturerId)).ToListAsync(ct);
        return rows.GroupBy(x => x.LecturerId).ToDictionary(g => g.Key, g => g.Select(x => x.CourseId).ToList());
    }

    public async Task SetCoursesAsync(int lecturerId, IReadOnlyCollection<int> courseIds, CancellationToken ct)
    {
        var existing = await db.Set<LecturerCourse>().Where(x => x.LecturerId == lecturerId).ToListAsync(ct);
        foreach (var row in existing.Where(x => !courseIds.Contains(x.CourseId))) db.Remove(row);
        foreach (var id in courseIds.Where(id => !existing.Any(x => x.CourseId == id)))
            db.Add(new LecturerCourse { LecturerId = lecturerId, CourseId = id });
    }

    public void Add(Lecturer lecturer) => db.Set<Lecturer>().Add(lecturer);
    public void Remove(Lecturer lecturer) => db.Set<Lecturer>().Remove(lecturer);
    public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}

public class RoomRepository(AppDbContext db) : IRoomRepository
{
    public async Task<(List<Room> Items, int Total)> SearchAsync(string? search, int? roomTypeId, RoomStatus? status, int page, int pageSize, CancellationToken ct)
    {
        var query = db.Set<Room>().AsNoTracking();
        if (!string.IsNullOrEmpty(search)) query = query.Where(x => x.Code.Contains(search) || x.Name.Contains(search) || x.Building.Contains(search));
        if (roomTypeId is not null) query = query.Where(x => x.RoomTypeId == roomTypeId);
        if (status is not null) query = query.Where(x => x.Status == status);
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(x => x.Building).ThenBy(x => x.Code).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public Task<Room?> FindAsync(int id, CancellationToken ct) => db.Set<Room>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public Task<bool> CodeExistsAsync(string code, int? exceptId, CancellationToken ct) => db.Set<Room>().AnyAsync(x => x.Code == code && x.Id != exceptId, ct);
    public Task<bool> IsUsedAsync(int roomId, CancellationToken ct) => db.Set<TimetableEntry>().AnyAsync(x => x.RoomId == roomId, ct);

    public async Task<Dictionary<int, List<EquipmentDto>>> GetEquipmentAsync(IReadOnlyCollection<int> roomIds, CancellationToken ct)
    {
        var rows = await db.Set<RoomEquipment>().AsNoTracking().Where(x => roomIds.Contains(x.RoomId)).ToListAsync(ct);
        return rows.GroupBy(x => x.RoomId).ToDictionary(g => g.Key, g => g.Select(x => new EquipmentDto(x.Name, x.Quantity, x.Status)).ToList());
    }

    public async Task SetEquipmentAsync(int roomId, IReadOnlyCollection<EquipmentDto> items, CancellationToken ct)
    {
        var existing = await db.Set<RoomEquipment>().Where(x => x.RoomId == roomId).ToListAsync(ct);
        foreach (var row in existing.Where(x => items.All(i => !string.Equals(i.Name, x.Name, StringComparison.OrdinalIgnoreCase)))) db.Remove(row);
        foreach (var item in items)
        {
            var row = existing.Find(x => string.Equals(x.Name, item.Name, StringComparison.OrdinalIgnoreCase));
            if (row is null) { row = new RoomEquipment { RoomId = roomId }; db.Add(row); }
            row.Name = item.Name;
            row.Quantity = item.Quantity;
            row.Status = item.Status;
        }
    }

    public void Add(Room room) => db.Set<Room>().Add(room);
    public void Remove(Room room) => db.Set<Room>().Remove(room);
    public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}

public class SectionRepository(AppDbContext db) : ISectionRepository
{
    public async Task<(List<CourseSection> Items, int Total)> SearchAsync(string? search, int? semesterId, SectionStatus? status, int page, int pageSize, CancellationToken ct)
    {
        var query = db.Set<CourseSection>().AsNoTracking();
        if (!string.IsNullOrEmpty(search)) query = query.Where(x => x.Code.Contains(search));
        if (semesterId is not null) query = query.Where(x => x.SemesterId == semesterId);
        if (status is not null) query = query.Where(x => x.Status == status);
        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(x => x.SemesterId).ThenBy(x => x.Code).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public Task<CourseSection?> FindAsync(int id, CancellationToken ct) => db.Set<CourseSection>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public Task<bool> CodeExistsAsync(int semesterId, string code, int? exceptId, CancellationToken ct) =>
        db.Set<CourseSection>().AnyAsync(x => x.SemesterId == semesterId && x.Code == code && x.Id != exceptId, ct);
    public Task<bool> IsScheduledAsync(int sectionId, CancellationToken ct) => db.Set<TimetableEntry>().AnyAsync(x => x.CourseSectionId == sectionId, ct);
    public Task<Dictionary<int, string>> GetLecturerNamesAsync(IReadOnlyCollection<int> lecturerIds, CancellationToken ct) =>
        db.Set<Lecturer>().AsNoTracking().Where(x => lecturerIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id, x => x.FullName, ct);
    public void Add(CourseSection section) => db.Set<CourseSection>().Add(section);
    public void Remove(CourseSection section) => db.Set<CourseSection>().Remove(section);
    public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}

public class TeachingPlanRepository(AppDbContext db) : ITeachingPlanRepository
{
    public async Task<(List<TeachingPlan> Items, int Total)> SearchAsync(int? semesterId, int page, int pageSize, CancellationToken ct)
    {
        var query = db.Set<TeachingPlan>().AsNoTracking();
        if (semesterId is not null) query = query.Where(x => x.SemesterId == semesterId);
        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(x => x.SemesterId).ThenBy(x => x.CourseId).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public Task<TeachingPlan?> FindAsync(int id, CancellationToken ct) => db.Set<TeachingPlan>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public Task<bool> ExistsAsync(int semesterId, int courseId, int cohortId, int? exceptId, CancellationToken ct) =>
        db.Set<TeachingPlan>().AnyAsync(x => x.SemesterId == semesterId && x.CourseId == courseId && x.CohortId == cohortId && x.Id != exceptId, ct);
    public void Add(TeachingPlan plan) => db.Set<TeachingPlan>().Add(plan);
    public void Remove(TeachingPlan plan) => db.Set<TeachingPlan>().Remove(plan);
    public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}

public class PeriodRepository(AppDbContext db) : IPeriodRepository
{
    public Task<List<PeriodDto>> GetAllAsync(CancellationToken ct) =>
        db.Set<Period>().AsNoTracking().OrderBy(x => x.PeriodNo).Select(x => new PeriodDto(x.PeriodNo, x.StartTime, x.EndTime)).ToListAsync(ct);

    public async Task<int> MaxUsedPeriodAsync(CancellationToken ct) =>
        await db.Set<TimetableEntry>().Select(x => (int?)(x.StartPeriod + x.PeriodCount - 1)).MaxAsync(ct) ?? 0;

    public async Task ReplaceAsync(IReadOnlyList<PeriodDto> items, CancellationToken ct)
    {
        var existing = await db.Set<Period>().ToListAsync(ct);
        foreach (var row in existing.Where(x => items.All(i => i.PeriodNo != x.PeriodNo))) db.Remove(row);
        foreach (var item in items)
        {
            var row = existing.Find(x => x.PeriodNo == item.PeriodNo);
            if (row is null) { row = new Period { PeriodNo = item.PeriodNo }; db.Add(row); }
            row.StartTime = item.StartTime;
            row.EndTime = item.EndTime;
        }
        await db.SaveChangesAsync(ct);
    }
}

public class TimetableRepository(AppDbContext db) : ITimetableRepository
{
    public Task<List<Timetable>> SearchAsync(int? semesterId, bool publishedOnly, CancellationToken ct)
    {
        var query = db.Set<Timetable>().AsNoTracking();
        if (semesterId is not null) query = query.Where(x => x.SemesterId == semesterId);
        if (publishedOnly) query = query.Where(x => x.Status == TimetableStatus.Published);
        return query.OrderByDescending(x => x.SemesterId).ThenByDescending(x => x.Version).ToListAsync(ct);
    }

    public Task<Timetable?> FindAsync(int id, CancellationToken ct) => db.Set<Timetable>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public Task<Timetable?> FindPublishedAsync(int semesterId, CancellationToken ct) =>
        db.Set<Timetable>().FirstOrDefaultAsync(x => x.SemesterId == semesterId && x.Status == TimetableStatus.Published, ct);

    public async Task<int> NextVersionAsync(int semesterId, CancellationToken ct) =>
        (await db.Set<Timetable>().Where(x => x.SemesterId == semesterId).Select(x => (int?)x.Version).MaxAsync(ct) ?? 0) + 1;

    public Task<Dictionary<int, int>> CountEntriesAsync(IReadOnlyCollection<int> timetableIds, CancellationToken ct) =>
        db.Set<TimetableEntry>().AsNoTracking().Where(x => timetableIds.Contains(x.TimetableId))
            .GroupBy(x => x.TimetableId).Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Count, ct);

    public Task<List<EntryRow>> GetRowsAsync(int timetableId, CancellationToken ct) =>
        (from e in db.Set<TimetableEntry>().AsNoTracking()
         where e.TimetableId == timetableId
         join s in db.Set<CourseSection>() on e.CourseSectionId equals s.Id
         join c in db.Set<Course>() on s.CourseId equals c.Id
         join r in db.Set<Room>() on e.RoomId equals r.Id
         join l in db.Set<Lecturer>() on s.LecturerId equals (int?)l.Id into ls
         from l in ls.DefaultIfEmpty()
         orderby e.DayOfWeek, e.StartPeriod, s.Code
         select new EntryRow(e.Id, s.Id, s.Code, s.Status, c.Id, c.Code, c.Name, c.TheoryPeriods + c.PracticePeriods, c.RequiredRoomTypeId,
             s.MaxStudents, s.LecturerId, l != null ? l.FullName : null, r.Id, r.Code, r.Capacity, r.Status, r.RoomTypeId,
             e.DayOfWeek, e.StartPeriod, e.PeriodCount, e.StartWeek, e.EndWeek)).ToListAsync(ct);

    public Task<List<SectionRef>> GetSectionsAsync(int semesterId, CancellationToken ct) =>
        db.Set<CourseSection>().AsNoTracking().Where(x => x.SemesterId == semesterId && x.Status != SectionStatus.Cancelled)
            .OrderBy(x => x.Code).Select(x => new SectionRef(x.Id, x.Code)).ToListAsync(ct);

    public Task<TimetableEntry?> FindEntryAsync(int entryId, CancellationToken ct) => db.Set<TimetableEntry>().FirstOrDefaultAsync(x => x.Id == entryId, ct);

    public async Task CopyEntriesAsync(int fromId, int toId, CancellationToken ct)
    {
        var source = await db.Set<TimetableEntry>().AsNoTracking().Where(x => x.TimetableId == fromId).ToListAsync(ct);
        foreach (var e in source)
            db.Add(new TimetableEntry
            {
                TimetableId = toId, CourseSectionId = e.CourseSectionId, RoomId = e.RoomId, DayOfWeek = e.DayOfWeek,
                StartPeriod = e.StartPeriod, PeriodCount = e.PeriodCount, StartWeek = e.StartWeek, EndWeek = e.EndWeek,
            });
    }

    public async Task RemoveEntriesAsync(int timetableId, CancellationToken ct)
    {
        foreach (var e in await db.Set<TimetableEntry>().Where(x => x.TimetableId == timetableId).ToListAsync(ct)) db.Remove(e);
    }

    public void Add(Timetable timetable) => db.Set<Timetable>().Add(timetable);
    public void Remove(Timetable timetable) => db.Set<Timetable>().Remove(timetable);
    public void AddEntry(TimetableEntry entry) => db.Set<TimetableEntry>().Add(entry);
    public void RemoveEntry(TimetableEntry entry) => db.Set<TimetableEntry>().Remove(entry);

    public async Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        await action();
        await transaction.CommitAsync(ct);
    }

    public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}

public class RegistrationRepository(AppDbContext db) : IRegistrationRepository
{
    public async Task<(List<RegistrationPeriod> Items, int Total)> SearchPeriodsAsync(int? semesterId, int page, int pageSize, CancellationToken ct)
    {
        var query = db.RegistrationPeriods.AsNoTracking();
        if (semesterId is not null) query = query.Where(x => x.SemesterId == semesterId);
        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(x => x.SemesterId).ThenBy(x => x.OpenAt)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public Task<RegistrationPeriod?> FindPeriodAsync(int id, CancellationToken ct) =>
        db.RegistrationPeriods.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<bool> PeriodExistsAsync(int semesterId, int trainingTypeId, int? exceptId, CancellationToken ct) =>
        db.RegistrationPeriods.AnyAsync(x => x.SemesterId == semesterId && x.TrainingTypeId == trainingTypeId && x.Id != exceptId, ct);

    public Task<bool> PeriodHasRegistrationsAsync(int periodId, CancellationToken ct) =>
        db.CourseRegistrations.AnyAsync(x => x.RegistrationPeriodId == periodId, ct);

    public void AddPeriod(RegistrationPeriod period) => db.RegistrationPeriods.Add(period);
    public void RemovePeriod(RegistrationPeriod period) => db.RegistrationPeriods.Remove(period);

    public Task<RegistrationStudent?> FindStudentByUserIdAsync(int userId, CancellationToken ct) =>
        (from s in db.Set<Student>().AsNoTracking()
         join c in db.Set<Curriculum>().AsNoTracking() on s.CurriculumId equals c.Id
         join tt in db.Set<TrainingType>().AsNoTracking() on c.TrainingTypeId equals tt.Id
         where s.UserId == userId
         select new RegistrationStudent(s.Id, s.CurriculumId, c.TrainingTypeId, s.Status, s.StudentCode, s.FullName, tt.Name))
        .FirstOrDefaultAsync(ct);

    public Task<RegistrationPeriod?> FindOpenPeriodAsync(int trainingTypeId, DateTime at, CancellationToken ct) =>
        db.RegistrationPeriods.AsNoTracking().Where(x => x.TrainingTypeId == trainingTypeId && x.OpenAt <= at && at < x.CloseAt)
            .OrderByDescending(x => x.OpenAt).FirstOrDefaultAsync(ct);

    public async Task<List<OpenPeriodOptionDto>> FindOpenPeriodsAsync(int trainingTypeId, DateTime at, CancellationToken ct)
    {
        var rows = await (from p in db.RegistrationPeriods.AsNoTracking()
                          join s in db.Set<Semester>().AsNoTracking() on p.SemesterId equals s.Id
                          where p.TrainingTypeId == trainingTypeId && p.OpenAt <= at && at < p.CloseAt
                          orderby p.OpenAt descending
                          select new
                          {
                              p.Id, p.SemesterId, s.Code, s.Name, s.AcademicYear,
                              p.OpenAt, p.CloseAt, p.MinCredits, p.MaxCredits,
                          }).ToListAsync(ct);
        return rows.Select(x => new OpenPeriodOptionDto(x.Id, x.SemesterId, x.Code, x.Name, x.AcademicYear,
            DateTime.SpecifyKind(x.OpenAt, DateTimeKind.Utc), DateTime.SpecifyKind(x.CloseAt, DateTimeKind.Utc),
            x.MinCredits, x.MaxCredits)).ToList();
    }

    public Task<Dictionary<int, int>> CountOpenSectionsBySemesterAsync(IReadOnlyCollection<int> semesterIds, CancellationToken ct) =>
        db.Set<CourseSection>().AsNoTracking()
            .Where(x => semesterIds.Contains(x.SemesterId) && x.Status == SectionStatus.Open)
            .GroupBy(x => x.SemesterId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count, ct);

    public Task<List<RegistrationSectionData>> GetOpenSectionsAsync(int periodId, int curriculumId, CancellationToken ct) =>
        (from p in db.RegistrationPeriods.AsNoTracking()
         join s in db.Set<CourseSection>().AsNoTracking() on p.SemesterId equals s.SemesterId
         join c in db.Set<Course>().AsNoTracking() on s.CourseId equals c.Id
         join cc in db.Set<CurriculumCourse>().AsNoTracking() on s.CourseId equals cc.CourseId
         join l in db.Set<Lecturer>().AsNoTracking() on s.LecturerId equals (int?)l.Id into ls
         from l in ls.DefaultIfEmpty()
         where p.Id == periodId && cc.CurriculumId == curriculumId && s.Status == SectionStatus.Open
         orderby c.Code, s.Code
         select new RegistrationSectionData(s.Id, s.Code, c.Id, c.Code, c.Name, c.Credits, s.MaxStudents, s.RegisteredCount,
             l != null ? l.FullName : null)).ToListAsync(ct);

    public Task<List<RegistrationPrerequisite>> GetPrerequisitesAsync(IReadOnlyCollection<int> courseIds, CancellationToken ct) =>
        db.Set<CoursePrerequisite>().AsNoTracking().Where(x => courseIds.Contains(x.CourseId))
            .Select(x => new RegistrationPrerequisite(x.CourseId, x.RequiredCourseId, x.Type)).ToListAsync(ct);

    public async Task<HashSet<int>> GetPassedCourseIdsAsync(int studentId, CancellationToken ct) =>
        (await (from result in db.CourseResults.AsNoTracking()
                join registration in db.CourseRegistrations.AsNoTracking() on result.CourseRegistrationId equals registration.Id
                join section in db.Set<CourseSection>().AsNoTracking() on registration.CourseSectionId equals section.Id
                where registration.StudentId == studentId && result.IsPassed && result.PublishedAt != null
                select section.CourseId).Distinct().ToListAsync(ct)).ToHashSet();

    public Task<List<RegisteredCourseData>> GetRegistrationsAsync(int studentId, int periodId, CancellationToken ct) =>
        (from registration in db.CourseRegistrations.AsNoTracking()
         join section in db.Set<CourseSection>().AsNoTracking() on registration.CourseSectionId equals section.Id
         join course in db.Set<Course>().AsNoTracking() on section.CourseId equals course.Id
         join l in db.Set<Lecturer>().AsNoTracking() on section.LecturerId equals (int?)l.Id into ls
         from l in ls.DefaultIfEmpty()
         where registration.StudentId == studentId && registration.RegistrationPeriodId == periodId && registration.Status == RegistrationStatus.Active
         orderby course.Code, section.Code
         select new RegisteredCourseData(registration.Id, section.Id, course.Id, section.Code, course.Code, course.Name,
             course.Credits, registration.Status, registration.RegisteredAt, l != null ? l.FullName : null)).ToListAsync(ct);

    public Task<List<RegistrationSchedule>> GetPublishedSchedulesAsync(int semesterId, CancellationToken ct) =>
        (from timetable in db.Set<Timetable>().AsNoTracking()
         join entry in db.Set<TimetableEntry>().AsNoTracking() on timetable.Id equals entry.TimetableId
         where timetable.SemesterId == semesterId && timetable.Status == TimetableStatus.Published
         select new RegistrationSchedule(entry.CourseSectionId, entry.DayOfWeek, entry.StartPeriod, entry.PeriodCount, entry.StartWeek, entry.EndWeek)).ToListAsync(ct);

    public Task<CourseRegistration?> FindActiveRegistrationAsync(int id, int studentId, CancellationToken ct) =>
        db.CourseRegistrations.FirstOrDefaultAsync(x => x.Id == id && x.StudentId == studentId && x.Status == RegistrationStatus.Active, ct);

    public async Task<bool> TryReserveSeatAsync(int sectionId, CancellationToken ct) =>
        await db.Set<CourseSection>().Where(x => x.Id == sectionId && x.Status == SectionStatus.Open && x.RegisteredCount < x.MaxStudents)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.RegisteredCount, x => x.RegisteredCount + 1), ct) == 1;

    public async Task<bool> TryReleaseSeatAsync(int sectionId, CancellationToken ct) =>
        await db.Set<CourseSection>().Where(x => x.Id == sectionId && x.RegisteredCount > 0)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.RegisteredCount, x => x.RegisteredCount - 1), ct) == 1;

    public void AddRegistration(CourseRegistration registration) => db.CourseRegistrations.Add(registration);

    public async Task<(List<StaffRegistrationDto> Items, int Total)> SearchStaffRegistrationsAsync(int? semesterId, int? periodId,
        int? sectionId, RegistrationStatus? status, string? search, int page, int pageSize, CancellationToken ct)
    {
        var query = from r in db.CourseRegistrations.AsNoTracking()
                    join p in db.RegistrationPeriods.AsNoTracking() on r.RegistrationPeriodId equals p.Id
                    join st in db.Set<Student>().AsNoTracking() on r.StudentId equals st.Id
                    join sec in db.Set<CourseSection>().AsNoTracking() on r.CourseSectionId equals sec.Id
                    join c in db.Set<Course>().AsNoTracking() on sec.CourseId equals c.Id
                    join res in db.CourseResults.AsNoTracking() on r.Id equals res.CourseRegistrationId into rs
                    from res in rs.DefaultIfEmpty()
                    select new
                    {
                        r.Id, r.StudentId, st.StudentCode, StudentName = st.FullName, r.CourseSectionId,
                        SectionCode = sec.Code, CourseId = c.Id, CourseCode = c.Code, CourseName = c.Name, c.Credits,
                        r.RegistrationPeriodId, p.SemesterId, r.Status, r.RegisteredAt,
                        TotalScore = res != null ? res.TotalScore : null,
                        IsPassed = res != null && res.IsPassed,
                        ResultPublishedAt = res != null ? res.PublishedAt : null,
                    };

        if (semesterId is not null) query = query.Where(x => x.SemesterId == semesterId);
        if (periodId is not null) query = query.Where(x => x.RegistrationPeriodId == periodId);
        if (sectionId is not null) query = query.Where(x => x.CourseSectionId == sectionId);
        if (status is not null) query = query.Where(x => x.Status == status);
        if (!string.IsNullOrEmpty(search))
            query = query.Where(x => x.StudentCode.Contains(search) || x.StudentName.Contains(search)
                || x.SectionCode.Contains(search) || x.CourseCode.Contains(search) || x.CourseName.Contains(search));

        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(x => x.RegisteredAt).ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new StaffRegistrationDto(x.Id, x.StudentId, x.StudentCode, x.StudentName, x.CourseSectionId,
                x.SectionCode, x.CourseId, x.CourseCode, x.CourseName, x.Credits, x.RegistrationPeriodId,
                x.SemesterId, x.Status, DateTime.SpecifyKind(x.RegisteredAt, DateTimeKind.Utc), x.TotalScore, x.IsPassed,
                x.ResultPublishedAt == null ? null : DateTime.SpecifyKind(x.ResultPublishedAt.Value, DateTimeKind.Utc)))
            .ToListAsync(ct);
        return (items, total);
    }

    public async Task<RegistrationStatisticsDto> GetPeriodStatisticsAsync(RegistrationPeriod period, CancellationToken ct)
    {
        var periodRows = await (from r in db.CourseRegistrations.AsNoTracking()
                                join sec in db.Set<CourseSection>().AsNoTracking() on r.CourseSectionId equals sec.Id
                                join c in db.Set<Course>().AsNoTracking() on sec.CourseId equals c.Id
                                where r.RegistrationPeriodId == period.Id
                                select new { r.StudentId, r.Status, c.Credits }).ToListAsync(ct);

        var activeRows = periodRows.Where(x => x.Status == RegistrationStatus.Active).ToList();
        var cancelledCount = periodRows.Count - activeRows.Count;
        var byStudent = activeRows.GroupBy(x => x.StudentId).Select(g => g.Sum(x => x.Credits)).ToList();
        var belowMin = period.MinCredits is decimal min ? byStudent.Count(c => c < min) : 0;

        var sections = await (from sec in db.Set<CourseSection>().AsNoTracking()
                              join c in db.Set<Course>().AsNoTracking() on sec.CourseId equals c.Id
                              where sec.SemesterId == period.SemesterId && sec.Status != SectionStatus.Cancelled
                              orderby c.Code, sec.Code
                              select new SectionRegistrationStatDto(sec.Id, sec.Code, c.Code, c.Name, c.Credits,
                                  sec.RegisteredCount, sec.MaxStudents, sec.Status)).ToListAsync(ct);

        var fullCount = sections.Count(x => x.RegisteredCount >= x.MaxStudents);
        var periodDto = new RegistrationPeriodDto(period.Id, period.SemesterId, period.TrainingTypeId!.Value,
            DateTime.SpecifyKind(period.OpenAt, DateTimeKind.Utc), DateTime.SpecifyKind(period.CloseAt, DateTimeKind.Utc),
            period.MinCredits, period.MaxCredits, sections.Count(x => x.Status == SectionStatus.Open));

        return new(periodDto, activeRows.Count, cancelledCount, byStudent.Count, belowMin, fullCount, sections);
    }

    public Task<bool> SectionExistsAsync(int sectionId, CancellationToken ct) =>
        db.Set<CourseSection>().AnyAsync(x => x.Id == sectionId, ct);

    public Task<List<SectionResultDto>> GetSectionResultsAsync(int sectionId, CancellationToken ct) =>
        (from r in db.CourseRegistrations.AsNoTracking()
         join st in db.Set<Student>().AsNoTracking() on r.StudentId equals st.Id
         join res in db.CourseResults.AsNoTracking() on r.Id equals res.CourseRegistrationId into rs
         from res in rs.DefaultIfEmpty()
         where r.CourseSectionId == sectionId && r.Status == RegistrationStatus.Active
         orderby st.StudentCode
         select new SectionResultDto(r.Id, st.Id, st.StudentCode, st.FullName,
             res != null ? res.TotalScore : null, res != null && res.IsPassed,
             res != null && res.PublishedAt != null ? DateTime.SpecifyKind(res.PublishedAt.Value, DateTimeKind.Utc) : null))
        .ToListAsync(ct);

    public Task<List<CourseRegistration>> GetActiveSectionRegistrationsAsync(int sectionId, CancellationToken ct) =>
        db.CourseRegistrations.Where(x => x.CourseSectionId == sectionId && x.Status == RegistrationStatus.Active).ToListAsync(ct);

    public Task<List<CourseResult>> GetCourseResultsByRegistrationIdsAsync(IReadOnlyCollection<int> registrationIds, CancellationToken ct) =>
        db.CourseResults.Where(x => registrationIds.Contains(x.CourseRegistrationId)).ToListAsync(ct);

    public void AddCourseResult(CourseResult result) => db.CourseResults.Add(result);

    public async Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        await action();
        await transaction.CommitAsync(ct);
    }

    public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}

public class AuditLogService(AppDbContext db) : IAuditLog
{
    public void Add(string action, string entityName, int entityId, string? detail) =>
        db.Set<AuditLog>().Add(new AuditLog { Action = action, EntityName = entityName, EntityId = entityId, Detail = detail });

    public Task<List<AuditEntryDto>> GetAsync(string entityName, int entityId, CancellationToken ct) =>
        (from a in db.Set<AuditLog>().AsNoTracking()
         where a.EntityName == entityName && a.EntityId == entityId
         join u in db.Users on a.CreatedBy equals (int?)u.Id into us
         from u in us.DefaultIfEmpty()
         orderby a.CreatedAt descending, a.Id descending
         select new AuditEntryDto(a.CreatedAt, u != null ? u.UserName : null, a.Action, a.Detail)).ToListAsync(ct);
}

public class EfRepository<T>(AppDbContext db) : IRepository<T> where T : CodedEntity
{
    public async Task<(List<T> Items, int Total)> SearchAsync(string? search, int page, int pageSize, CancellationToken ct)
    {
        var query = db.Set<T>().AsNoTracking();
        if (!string.IsNullOrEmpty(search))
            query = query.Where(x => x.Code.Contains(search) || x.Name.Contains(search));
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(x => x.Code).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public Task<T?> FindAsync(int id, CancellationToken ct) => db.Set<T>().FirstOrDefaultAsync(x => x.Id == id, ct);
    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct) => db.Set<T>().AnyAsync(predicate, ct);
    public async Task<bool> IsReferencedAsync(int id, CancellationToken ct) => typeof(T).Name switch
    {
        nameof(Major) => await db.Set<Curriculum>().AnyAsync(x => x.MajorId == id, ct)
            || await db.Set<AdministrativeClass>().AnyAsync(x => x.MajorId == id, ct),
        nameof(EducationLevel) => await db.Set<Curriculum>().AnyAsync(x => x.EducationLevelId == id, ct),
        nameof(TrainingType) => await db.Set<Curriculum>().AnyAsync(x => x.TrainingTypeId == id, ct),
        nameof(Cohort) => await db.Set<Curriculum>().AnyAsync(x => x.CohortId == id, ct)
            || await db.Set<AdministrativeClass>().AnyAsync(x => x.CohortId == id, ct)
            || await db.Set<TeachingPlan>().AnyAsync(x => x.CohortId == id, ct),
        nameof(DeliveryMode) => await db.Set<Student>().AnyAsync(x => x.DeliveryModeId == id, ct),
        nameof(AdministrativeClass) => await db.Set<Student>().AnyAsync(x => x.ClassId == id, ct),
        nameof(Semester) => await db.Set<CourseSection>().AnyAsync(x => x.SemesterId == id, ct)
            || await db.Set<TeachingPlan>().AnyAsync(x => x.SemesterId == id, ct)
            || await db.Set<Timetable>().AnyAsync(x => x.SemesterId == id, ct),
        nameof(RoomType) => await db.Set<Room>().AnyAsync(x => x.RoomTypeId == id, ct)
            || await db.Set<Course>().AnyAsync(x => x.RequiredRoomTypeId == id, ct),
        _ => false,
    };
    public void Add(T entity) => db.Set<T>().Add(entity);
    public void Remove(T entity) => db.Set<T>().Remove(entity);
    public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}

public class DepartmentRepository(AppDbContext db) : IDepartmentRepository
{
    public async Task<(List<Department> Items, int Total)> SearchAsync(string? search, int page, int pageSize, CancellationToken ct)
    {
        var query = db.Departments.AsNoTracking();
        if (!string.IsNullOrEmpty(search))
            query = query.Where(x => x.Code.Contains(search) || x.Name.Contains(search));
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(x => x.Code).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public Task<Department?> FindAsync(int id, CancellationToken ct) => db.Departments.FirstOrDefaultAsync(x => x.Id == id, ct);
    public Task<bool> CodeExistsAsync(string code, int? exceptId, CancellationToken ct) =>
        db.Departments.AnyAsync(x => x.Code == code && x.Id != exceptId, ct);
    // Soft delete bypasses foreign keys, so every referencing table is checked here.
    public async Task<bool> HasChildrenAsync(int id, CancellationToken ct) =>
        await db.Departments.AnyAsync(x => x.ParentId == id, ct) || await db.Set<Major>().AnyAsync(x => x.DepartmentId == id, ct)
        || await db.Set<Lecturer>().AnyAsync(x => x.DepartmentId == id, ct);
    public void Add(Department department) => db.Departments.Add(department);
    public void Remove(Department department) => db.Departments.Remove(department);
    public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}
