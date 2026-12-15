namespace SAMS.AI.Domain;

public abstract class Entity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
}

public enum DepartmentType : byte { School = 1, Faculty = 2, Institute = 3, Division = 4 }

public abstract class CodedEntity : Entity
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
}

public class EducationLevel : CodedEntity;
public class TrainingType : CodedEntity;
public class DeliveryMode : CodedEntity;
public class Major : CodedEntity { public int DepartmentId { get; set; } public int? ParentMajorId { get; set; } }

public class Semester : CodedEntity
{
    public string AcademicYear { get; set; } = "";
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}

public class Cohort : CodedEntity { public int AdmissionYear { get; set; } }

public class Course : CodedEntity
{
    public decimal Credits { get; set; }
    public int TheoryPeriods { get; set; }
    public int PracticePeriods { get; set; }
    public int? RequiredRoomTypeId { get; set; }
}

/// <summary>Prerequisite = must have passed; MustPrecede = must have studied earlier; Corequisite = studied in the same term.</summary>
public enum PrerequisiteType : byte { Prerequisite = 1, MustPrecede = 2, Corequisite = 3 }
public class CoursePrerequisite : Entity { public int CourseId { get; set; } public int RequiredCourseId { get; set; } public PrerequisiteType Type { get; set; } }

public enum CurriculumStatus : byte { Draft = 1, Approved = 2, Retired = 3 }

public class Curriculum : Entity
{
    public int MajorId { get; set; }
    public int CohortId { get; set; }
    public int EducationLevelId { get; set; }
    public int TrainingTypeId { get; set; }
    public int Version { get; set; }
    public decimal RequiredCredits { get; set; }
    public CurriculumStatus Status { get; set; }
}

public class CurriculumCourse : Entity
{
    public int CurriculumId { get; set; }
    public int CourseId { get; set; }
    public bool IsRequired { get; set; }
    public string? ElectiveGroup { get; set; }
    public int? SuggestedTerm { get; set; }
}

public class AdministrativeClass : CodedEntity { public int CohortId { get; set; } public int MajorId { get; set; } }

public enum StudentStatus : byte { Studying = 1, OnLeave = 2, Withdrawn = 3, Graduated = 4 }

public class Student : Entity
{
    /// <summary>Optional link to the login account used by the student portal.</summary>
    public int? UserId { get; set; }
    public string StudentCode { get; set; } = "";
    public string FullName { get; set; } = "";
    public DateOnly DateOfBirth { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public int CurriculumId { get; set; }
    public int? ClassId { get; set; }
    public int DeliveryModeId { get; set; }
    public StudentStatus Status { get; set; }
}

public class Lecturer : Entity
{
    public string LecturerCode { get; set; } = "";
    public string FullName { get; set; } = "";
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public int DepartmentId { get; set; }
    public bool IsActive { get; set; } = true;
}

public class LecturerCourse : Entity { public int LecturerId { get; set; } public int CourseId { get; set; } }

public class RoomType : CodedEntity;
public enum RoomStatus : byte { Active = 1, UnderMaintenance = 2, Retired = 3 }

public class Room : CodedEntity
{
    public string Building { get; set; } = "";
    public int RoomTypeId { get; set; }
    public int Capacity { get; set; }
    public RoomStatus Status { get; set; } = RoomStatus.Active;
}

public enum EquipmentStatus : byte { Working = 1, Broken = 2 }
public class RoomEquipment : Entity { public int RoomId { get; set; } public string Name { get; set; } = ""; public int Quantity { get; set; } public EquipmentStatus Status { get; set; } }

public enum SectionStatus : byte { Planned = 1, Open = 2, Closed = 3, Cancelled = 4 }

public class CourseSection : Entity
{
    public string Code { get; set; } = "";
    public int CourseId { get; set; }
    public int SemesterId { get; set; }
    public int? LecturerId { get; set; }
    public int MaxStudents { get; set; }
    /// <summary>Only the registration module changes this, with one conditional UPDATE.</summary>
    public int RegisteredCount { get; set; }
    public SectionStatus Status { get; set; } = SectionStatus.Planned;
    public string? CancelReason { get; set; }
    public byte[] RowVersion { get; set; } = [];
}

public class TeachingPlan : Entity { public int SemesterId { get; set; } public int CourseId { get; set; } public int CohortId { get; set; } public int ExpectedStudents { get; set; } }

public class Period : Entity { public int PeriodNo { get; set; } public TimeOnly StartTime { get; set; } public TimeOnly EndTime { get; set; } }

public enum TimetableStatus : byte { Draft = 1, Approved = 2, Published = 3, Archived = 4 }

public class Timetable : Entity
{
    public int SemesterId { get; set; }
    public int Version { get; set; }
    public TimetableStatus Status { get; set; } = TimetableStatus.Draft;
    public string? Note { get; set; }
    public int? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
}

/// <summary>DayOfWeek 1 = Monday ... 7 = Sunday. Weeks count from the week that contains the semester start date.</summary>
public class TimetableEntry : Entity
{
    public int TimetableId { get; set; }
    public int CourseSectionId { get; set; }
    public int RoomId { get; set; }
    public int DayOfWeek { get; set; }
    public int StartPeriod { get; set; }
    public int PeriodCount { get; set; }
    public int StartWeek { get; set; }
    public int EndWeek { get; set; }
}

public class RegistrationPeriod : Entity
{
    public int SemesterId { get; set; }
    public DateTime OpenAt { get; set; }
    public DateTime CloseAt { get; set; }
    public decimal? MinCredits { get; set; }
    public decimal? MaxCredits { get; set; }
    public int? TrainingTypeId { get; set; }
}

public enum RegistrationStatus : byte { Active = 1, Cancelled = 2 }

public class CourseRegistration : Entity
{
    public int StudentId { get; set; }
    public int CourseSectionId { get; set; }
    public int RegistrationPeriodId { get; set; }
    public RegistrationStatus Status { get; set; } = RegistrationStatus.Active;
    public DateTime RegisteredAt { get; set; }
}

public class CourseResult : Entity
{
    public int CourseRegistrationId { get; set; }
    public decimal? TotalScore { get; set; }
    public bool IsPassed { get; set; }
    public DateTime? PublishedAt { get; set; }
}

/// <summary>Append-only. Who and when come from CreatedBy and CreatedAt.</summary>
public class AuditLog : Entity
{
    public string Action { get; set; } = "";
    public string EntityName { get; set; } = "";
    public int EntityId { get; set; }
    public string? Detail { get; set; }
}

public class Department : CodedEntity
{
    public DepartmentType Type { get; set; }
    public int? ParentId { get; set; }
}

public class User : Entity
{
    public string UserName { get; set; } = "";
    public string? Email { get; set; }
    public string PasswordHash { get; set; } = "";
    public bool IsActive { get; set; } = true;
}

public class Role : CodedEntity;
public class Permission : CodedEntity;
public class UserRole : Entity { public int UserId { get; set; } public int RoleId { get; set; } public int? DepartmentId { get; set; } }
public class RolePermission : Entity { public int RoleId { get; set; } public int PermissionId { get; set; } }

public class RefreshToken : Entity
{
    public int UserId { get; set; }
    public string TokenHash { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
}

public static class Permissions { public const string OrgWrite = "org.write"; public const string CurriculumWrite = "curriculum.write"; public const string PeopleRead = "people.read"; public const string PeopleWrite = "people.write"; public const string FacilityWrite = "facility.write"; public const string PlanningWrite = "planning.write"; public const string RegistrationWrite = "registration.write"; public const string TimetableWrite = "timetable.write"; public const string TimetableApprove = "timetable.approve"; public const string UsersManage = "users.manage"; }

public static class RoleCodes { public const string Admin = "Admin"; }
