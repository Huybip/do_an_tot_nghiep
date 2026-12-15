using System.ComponentModel.DataAnnotations;
using SAMS.AI.Application.Modules.Academic;
using SAMS.AI.Application.Modules.Catalogs;
using SAMS.AI.Domain;

namespace SAMS.AI.Application.Modules.People;

// ---- administrative classes ----
public record ClassRequest([Required, MaxLength(20)] string Code, [Required, MaxLength(200)] string Name,
    [Range(1, int.MaxValue)] int MajorId, [Range(1, int.MaxValue)] int CohortId) : CatalogRequest(Code, Name);
public record ClassDto(int Id, string Code, string Name, int MajorId, int CohortId) : CatalogDto(Id, Code, Name);

public class ClassService(IRepository<AdministrativeClass> repository, IRepository<Major> majors, IRepository<Cohort> cohorts)
    : CatalogService<AdministrativeClass, ClassRequest>(repository)
{
    protected override async Task ApplyAsync(AdministrativeClass entity, ClassRequest request, CancellationToken ct)
    {
        if (await majors.FindAsync(request.MajorId, ct) is null) throw new AppException(422, "Không tìm thấy ngành.", "majorId");
        if (await cohorts.FindAsync(request.CohortId, ct) is null) throw new AppException(422, "Không tìm thấy khóa tuyển sinh.", "cohortId");
        entity.MajorId = request.MajorId;
        entity.CohortId = request.CohortId;
    }

    protected override object Map(AdministrativeClass e) => new ClassDto(e.Id, e.Code, e.Name, e.MajorId, e.CohortId);
}

// ---- students ----
public record StudentRequest(
    [Required, MaxLength(20)] string StudentCode,
    [Required, MaxLength(100)] string FullName,
    DateOnly DateOfBirth,
    [EmailAddress, MaxLength(254)] string? Email,
    [MaxLength(20)] string? Phone,
    [Range(1, int.MaxValue)] int CurriculumId,
    int? ClassId,
    [Range(1, int.MaxValue)] int DeliveryModeId,
    [EnumDataType(typeof(StudentStatus))] StudentStatus Status,
    int? UserId = null);

public record StudentDto(int Id, string StudentCode, string FullName, DateOnly DateOfBirth, string? Email, string? Phone,
    int CurriculumId, int? ClassId, int DeliveryModeId, StudentStatus Status, int? UserId);

public record LinkableUserDto(int Id, string UserName);

public interface IStudentRepository
{
    Task<(List<Student> Items, int Total)> SearchAsync(string? search, StudentStatus? status, int? classId, int page, int pageSize, CancellationToken ct);
    Task<Student?> FindAsync(int id, CancellationToken ct);
    Task<bool> CodeExistsAsync(string code, int? exceptId, CancellationToken ct);
    Task<bool> UserExistsAsync(int userId, CancellationToken ct);
    Task<bool> UserIdExistsAsync(int userId, int? exceptId, CancellationToken ct);
    Task<List<LinkableUserDto>> SearchLinkableUsersAsync(string? search, int? includeUserId, CancellationToken ct);
    void Add(Student student);
    void Remove(Student student);
    Task SaveAsync(CancellationToken ct);
}

public class StudentService(IStudentRepository students, ICurriculumRepository curricula, IRepository<Major> majors,
    IRepository<AdministrativeClass> classes, IRepository<DeliveryMode> modes)
{
    public async Task<PagedResult<StudentDto>> SearchAsync(string? search, StudentStatus? status, int? classId, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Clamp(page, 1, 100_000);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var (items, total) = await students.SearchAsync(search?.Trim(), status, classId, page, pageSize, ct);
        return new(items.Select(Map).ToList(), page, pageSize, total);
    }

    public async Task<StudentDto> SaveAsync(int? id, StudentRequest r, CancellationToken ct)
    {
        Student student;
        if (id is int existing) student = await students.FindAsync(existing, ct) ?? throw new AppException(404, "Không tìm thấy người học.");
        else student = new Student();

        var code = r.StudentCode.Trim().ToUpperInvariant();
        if (await students.CodeExistsAsync(code, id, ct)) throw new AppException(409, "Mã người học đã tồn tại.", "studentCode");
        if (r.DateOfBirth.Year < 1900 || r.DateOfBirth > DateOnly.FromDateTime(DateTime.UtcNow))
            throw new AppException(422, "Ngày sinh không hợp lệ.", "dateOfBirth");

        var curriculum = await curricula.FindAsync(r.CurriculumId, ct) ?? throw new AppException(422, "Không tìm thấy chương trình đào tạo.", "curriculumId");
        if (curriculum.Status != CurriculumStatus.Approved) throw new AppException(422, "Chương trình đào tạo chưa được duyệt.", "curriculumId");
        if (await modes.FindAsync(r.DeliveryModeId, ct) is null) throw new AppException(422, "Không tìm thấy phương thức đào tạo.", "deliveryModeId");
        if (r.UserId is int userId)
        {
            if (!await students.UserExistsAsync(userId, ct)) throw new AppException(422, "Không tìm thấy tài khoản.", "userId");
            if (await students.UserIdExistsAsync(userId, id, ct)) throw new AppException(409, "Tài khoản đã được liên kết với người học khác.", "userId");
        }

        if (r.ClassId is int classId)
        {
            var cls = await classes.FindAsync(classId, ct) ?? throw new AppException(422, "Không tìm thấy lớp hành chính.", "classId");
            // Proposed rule (OPEN-020): the class must belong to the curriculum's cohort and major (or the parent major of a specialisation).
            var major = await majors.FindAsync(curriculum.MajorId, ct);
            if (cls.CohortId != curriculum.CohortId || (cls.MajorId != curriculum.MajorId && cls.MajorId != major?.ParentMajorId))
                throw new AppException(422, "Lớp không cùng ngành và khóa với chương trình đào tạo.", "classId");
        }

        student.StudentCode = code;
        student.FullName = r.FullName.Trim();
        student.DateOfBirth = r.DateOfBirth;
        student.Email = string.IsNullOrWhiteSpace(r.Email) ? null : r.Email.Trim().ToLowerInvariant();
        student.Phone = string.IsNullOrWhiteSpace(r.Phone) ? null : r.Phone.Trim();
        student.CurriculumId = r.CurriculumId;
        student.ClassId = r.ClassId;
        student.DeliveryModeId = r.DeliveryModeId;
        student.Status = r.Status;
        student.UserId = r.UserId;
        if (id is null) students.Add(student);
        await students.SaveAsync(ct);
        return Map(student);
    }

    public Task<List<LinkableUserDto>> SearchLinkableUsersAsync(string? search, int? includeUserId, CancellationToken ct) =>
        students.SearchLinkableUsersAsync(search, includeUserId, ct);

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var student = await students.FindAsync(id, ct) ?? throw new AppException(404, "Không tìm thấy người học.");
        students.Remove(student);
        await students.SaveAsync(ct);
    }

    private static StudentDto Map(Student s) => new(s.Id, s.StudentCode, s.FullName, s.DateOfBirth, s.Email, s.Phone,
        s.CurriculumId, s.ClassId, s.DeliveryModeId, s.Status, s.UserId);
}

// ---- lecturers ----
public record LecturerRequest(
    [Required, MaxLength(20)] string LecturerCode,
    [Required, MaxLength(100)] string FullName,
    [EmailAddress, MaxLength(254)] string? Email,
    [MaxLength(20)] string? Phone,
    [Range(1, int.MaxValue)] int DepartmentId,
    bool IsActive,
    [Required] List<int> CourseIds);

public record LecturerDto(int Id, string LecturerCode, string FullName, string? Email, string? Phone, int DepartmentId, bool IsActive, List<int> CourseIds);

public interface ILecturerRepository
{
    Task<(List<Lecturer> Items, int Total)> SearchAsync(string? search, int page, int pageSize, CancellationToken ct);
    Task<Lecturer?> FindAsync(int id, CancellationToken ct);
    Task<bool> CodeExistsAsync(string code, int? exceptId, CancellationToken ct);
    Task<bool> IsAssignedAsync(int id, CancellationToken ct);
    Task<Dictionary<int, List<int>>> GetCourseIdsAsync(IReadOnlyCollection<int> lecturerIds, CancellationToken ct);
    Task SetCoursesAsync(int lecturerId, IReadOnlyCollection<int> courseIds, CancellationToken ct);
    void Add(Lecturer lecturer);
    void Remove(Lecturer lecturer);
    Task SaveAsync(CancellationToken ct);
}

public class LecturerService(ILecturerRepository lecturers, ICourseRepository courses, IRepository<Department> departments)
{
    public async Task<PagedResult<LecturerDto>> SearchAsync(string? search, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Clamp(page, 1, 100_000);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var (items, total) = await lecturers.SearchAsync(search?.Trim(), page, pageSize, ct);
        var ids = await lecturers.GetCourseIdsAsync(items.Select(x => x.Id).ToList(), ct);
        return new(items.Select(l => Map(l, ids.GetValueOrDefault(l.Id) ?? [])).ToList(), page, pageSize, total);
    }

    public async Task<LecturerDto> SaveAsync(int? id, LecturerRequest r, CancellationToken ct)
    {
        Lecturer lecturer;
        if (id is int existing) lecturer = await lecturers.FindAsync(existing, ct) ?? throw new AppException(404, "Không tìm thấy giảng viên.");
        else lecturer = new Lecturer();

        var code = r.LecturerCode.Trim().ToUpperInvariant();
        if (await lecturers.CodeExistsAsync(code, id, ct)) throw new AppException(409, "Mã giảng viên đã tồn tại.", "lecturerCode");
        if (await departments.FindAsync(r.DepartmentId, ct) is null) throw new AppException(422, "Không tìm thấy đơn vị.", "departmentId");
        var courseIds = r.CourseIds.Distinct().ToList();
        if ((await courses.GetCreditsAsync(courseIds, ct)).Count != courseIds.Count)
            throw new AppException(422, "Có học phần không tồn tại.", "courseIds");

        lecturer.LecturerCode = code;
        lecturer.FullName = r.FullName.Trim();
        lecturer.Email = string.IsNullOrWhiteSpace(r.Email) ? null : r.Email.Trim().ToLowerInvariant();
        lecturer.Phone = string.IsNullOrWhiteSpace(r.Phone) ? null : r.Phone.Trim();
        lecturer.DepartmentId = r.DepartmentId;
        lecturer.IsActive = r.IsActive;
        if (id is null) lecturers.Add(lecturer);
        await lecturers.SaveAsync(ct);
        await lecturers.SetCoursesAsync(lecturer.Id, courseIds, ct);
        await lecturers.SaveAsync(ct);
        return Map(lecturer, courseIds);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var lecturer = await lecturers.FindAsync(id, ct) ?? throw new AppException(404, "Không tìm thấy giảng viên.");
        if (await lecturers.IsAssignedAsync(id, ct)) throw new AppException(422, "Giảng viên đang được phân công lớp học phần.");
        await lecturers.SetCoursesAsync(id, [], ct);
        lecturers.Remove(lecturer);
        await lecturers.SaveAsync(ct);
    }

    private static LecturerDto Map(Lecturer l, List<int> courseIds) =>
        new(l.Id, l.LecturerCode, l.FullName, l.Email, l.Phone, l.DepartmentId, l.IsActive, courseIds);
}
