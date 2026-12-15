using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SAMS.AI.Application;
using SAMS.AI.Domain;

namespace SAMS.AI.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options, ICurrentUser currentUser) : DbContext(options)
{
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<RegistrationPeriod> RegistrationPeriods => Set<RegistrationPeriod>();
    public DbSet<CourseRegistration> CourseRegistrations => Set<CourseRegistration>();
    public DbSet<CourseResult> CourseResults => Set<CourseResult>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var departments = Table<Department>(model, "org", "Departments");
        departments.Property(x => x.Code).HasMaxLength(20).IsUnicode(false);
        departments.Property(x => x.Name).HasMaxLength(200);
        departments.HasIndex(x => x.Code).IsUnique().HasFilter("[IsDeleted] = 0");
        departments.HasOne<Department>().WithMany().HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.NoAction);
        departments.ToTable(t => t.HasCheckConstraint("CK_Departments_Type", "[Type] BETWEEN 1 AND 4"));

        var users = Table<User>(model, "auth", "Users");
        users.Property(x => x.UserName).HasMaxLength(50);
        users.Property(x => x.PasswordHash).HasMaxLength(200);
        users.Property(x => x.Email).HasMaxLength(254);
        users.HasIndex(x => x.Email).IsUnique().HasFilter("[IsDeleted] = 0 AND [Email] IS NOT NULL");
        users.HasIndex(x => x.UserName).IsUnique().HasFilter("[IsDeleted] = 0");

        var roles = Table<Role>(model, "auth", "Roles");
        roles.Property(x => x.Code).HasMaxLength(50).IsUnicode(false);
        roles.Property(x => x.Name).HasMaxLength(100);
        roles.HasIndex(x => x.Code).IsUnique().HasFilter("[IsDeleted] = 0");

        var permissions = Table<Permission>(model, "auth", "Permissions");
        permissions.Property(x => x.Code).HasMaxLength(50).IsUnicode(false);
        permissions.Property(x => x.Name).HasMaxLength(100);
        permissions.HasIndex(x => x.Code).IsUnique().HasFilter("[IsDeleted] = 0");

        var userRoles = Table<UserRole>(model, "auth", "UserRoles");
        userRoles.HasIndex(x => new { x.UserId, x.RoleId, x.DepartmentId }).IsUnique().HasFilter("[IsDeleted] = 0");
        userRoles.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.NoAction);
        userRoles.HasOne<Role>().WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.NoAction);
        userRoles.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.NoAction);

        var rolePermissions = Table<RolePermission>(model, "auth", "RolePermissions");
        rolePermissions.HasIndex(x => new { x.RoleId, x.PermissionId }).IsUnique().HasFilter("[IsDeleted] = 0");
        rolePermissions.HasOne<Role>().WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.NoAction);
        rolePermissions.HasOne<Permission>().WithMany().HasForeignKey(x => x.PermissionId).OnDelete(DeleteBehavior.NoAction);

        var tokens = Table<RefreshToken>(model, "auth", "RefreshTokens");
        tokens.Property(x => x.ExpiresAt).HasPrecision(0);
        tokens.Property(x => x.RevokedAt).HasPrecision(0);
        tokens.Property(x => x.TokenHash).HasMaxLength(64).IsUnicode(false);
        tokens.HasIndex(x => x.TokenHash).IsUnique();
        tokens.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.NoAction);

        Catalog<EducationLevel>(model, "academic", "EducationLevels");
        Catalog<TrainingType>(model, "academic", "TrainingTypes");
        Catalog<DeliveryMode>(model, "academic", "DeliveryModes");

        var majors = Catalog<Major>(model, "org", "Majors");
        majors.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.NoAction);
        majors.HasOne<Major>().WithMany().HasForeignKey(x => x.ParentMajorId).OnDelete(DeleteBehavior.NoAction);

        Catalog<Cohort>(model, "academic", "Cohorts")
            .ToTable(t => t.HasCheckConstraint("CK_Cohorts_Year", "[AdmissionYear] BETWEEN 1990 AND 2100"));

        var courses = Catalog<Course>(model, "academic", "Courses");
        courses.Property(x => x.Credits).HasPrecision(4, 1);
        courses.ToTable(t => t.HasCheckConstraint("CK_Courses_Credits", "[Credits] > 0"));
        courses.HasOne<RoomType>().WithMany().HasForeignKey(x => x.RequiredRoomTypeId).OnDelete(DeleteBehavior.NoAction);

        Catalog<RoomType>(model, "facility", "RoomTypes");
        var rooms = Catalog<Room>(model, "facility", "Rooms");
        rooms.Property(x => x.Building).HasMaxLength(100);
        rooms.HasOne<RoomType>().WithMany().HasForeignKey(x => x.RoomTypeId).OnDelete(DeleteBehavior.NoAction);
        rooms.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Rooms_Capacity", "[Capacity] > 0");
            t.HasCheckConstraint("CK_Rooms_Status", "[Status] BETWEEN 1 AND 3");
        });

        var equipment = Table<RoomEquipment>(model, "facility", "RoomEquipment");
        equipment.Property(x => x.Name).HasMaxLength(100);
        equipment.HasIndex(x => new { x.RoomId, x.Name }).IsUnique().HasFilter("[IsDeleted] = 0");
        equipment.HasOne<Room>().WithMany().HasForeignKey(x => x.RoomId).OnDelete(DeleteBehavior.NoAction);
        equipment.ToTable(t =>
        {
            t.HasCheckConstraint("CK_RoomEquipment_Quantity", "[Quantity] > 0");
            t.HasCheckConstraint("CK_RoomEquipment_Status", "[Status] BETWEEN 1 AND 2");
        });

        var sections = Table<CourseSection>(model, "academic", "CourseSections");
        sections.Property(x => x.Code).HasMaxLength(30).IsUnicode(false);
        sections.Property(x => x.CancelReason).HasMaxLength(500);
        sections.Property(x => x.RowVersion).IsRowVersion();
        sections.HasIndex(x => new { x.SemesterId, x.Code }).IsUnique().HasFilter("[IsDeleted] = 0");
        sections.HasOne<Course>().WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.NoAction);
        sections.HasOne<Semester>().WithMany().HasForeignKey(x => x.SemesterId).OnDelete(DeleteBehavior.NoAction);
        sections.HasOne<Lecturer>().WithMany().HasForeignKey(x => x.LecturerId).OnDelete(DeleteBehavior.NoAction);
        sections.ToTable(t =>
        {
            t.HasCheckConstraint("CK_CourseSections_Size", "[MaxStudents] > 0 AND [RegisteredCount] BETWEEN 0 AND [MaxStudents]");
            t.HasCheckConstraint("CK_CourseSections_Status", "[Status] BETWEEN 1 AND 4");
        });

        var plans = Table<TeachingPlan>(model, "academic", "TeachingPlans");
        plans.HasIndex(x => new { x.SemesterId, x.CourseId, x.CohortId }).IsUnique().HasFilter("[IsDeleted] = 0");
        plans.HasOne<Semester>().WithMany().HasForeignKey(x => x.SemesterId).OnDelete(DeleteBehavior.NoAction);
        plans.HasOne<Course>().WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.NoAction);
        plans.HasOne<Cohort>().WithMany().HasForeignKey(x => x.CohortId).OnDelete(DeleteBehavior.NoAction);
        plans.ToTable(t => t.HasCheckConstraint("CK_TeachingPlans_Expected", "[ExpectedStudents] > 0"));

        var prerequisites = Table<CoursePrerequisite>(model, "academic", "CoursePrerequisites");
        prerequisites.HasIndex(x => new { x.CourseId, x.RequiredCourseId, x.Type }).IsUnique().HasFilter("[IsDeleted] = 0");
        prerequisites.HasOne<Course>().WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.NoAction);
        prerequisites.HasOne<Course>().WithMany().HasForeignKey(x => x.RequiredCourseId).OnDelete(DeleteBehavior.NoAction);
        prerequisites.ToTable(t => t.HasCheckConstraint("CK_CoursePrerequisites_Self", "[CourseId] <> [RequiredCourseId]"));

        var curriculums = Table<Curriculum>(model, "academic", "Curriculums");
        curriculums.Property(x => x.RequiredCredits).HasPrecision(5, 1);
        curriculums.HasIndex(x => new { x.MajorId, x.CohortId, x.EducationLevelId, x.TrainingTypeId, x.Version })
            .IsUnique().HasFilter("[IsDeleted] = 0");
        curriculums.HasOne<Major>().WithMany().HasForeignKey(x => x.MajorId).OnDelete(DeleteBehavior.NoAction);
        curriculums.HasOne<Cohort>().WithMany().HasForeignKey(x => x.CohortId).OnDelete(DeleteBehavior.NoAction);
        curriculums.HasOne<EducationLevel>().WithMany().HasForeignKey(x => x.EducationLevelId).OnDelete(DeleteBehavior.NoAction);
        curriculums.HasOne<TrainingType>().WithMany().HasForeignKey(x => x.TrainingTypeId).OnDelete(DeleteBehavior.NoAction);

        var curriculumCourses = Table<CurriculumCourse>(model, "academic", "CurriculumCourses");
        curriculumCourses.Property(x => x.ElectiveGroup).HasMaxLength(50);
        curriculumCourses.HasIndex(x => new { x.CurriculumId, x.CourseId }).IsUnique().HasFilter("[IsDeleted] = 0");
        curriculumCourses.HasOne<Curriculum>().WithMany().HasForeignKey(x => x.CurriculumId).OnDelete(DeleteBehavior.NoAction);
        curriculumCourses.HasOne<Course>().WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.NoAction);

        var classes = Catalog<AdministrativeClass>(model, "learner", "AdministrativeClasses");
        classes.HasOne<Cohort>().WithMany().HasForeignKey(x => x.CohortId).OnDelete(DeleteBehavior.NoAction);
        classes.HasOne<Major>().WithMany().HasForeignKey(x => x.MajorId).OnDelete(DeleteBehavior.NoAction);

        var students = Table<Student>(model, "learner", "Students");
        students.Property(x => x.StudentCode).HasMaxLength(20).IsUnicode(false);
        students.Property(x => x.FullName).HasMaxLength(100);
        students.Property(x => x.Email).HasMaxLength(254);
        students.Property(x => x.Phone).HasMaxLength(20).IsUnicode(false);
        students.HasIndex(x => x.StudentCode).IsUnique().HasFilter("[IsDeleted] = 0");
        students.HasIndex(x => x.UserId).IsUnique().HasFilter("[IsDeleted] = 0 AND [UserId] IS NOT NULL");
        students.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.NoAction);
        students.HasOne<Curriculum>().WithMany().HasForeignKey(x => x.CurriculumId).OnDelete(DeleteBehavior.NoAction);
        students.HasOne<AdministrativeClass>().WithMany().HasForeignKey(x => x.ClassId).OnDelete(DeleteBehavior.NoAction);
        students.HasOne<DeliveryMode>().WithMany().HasForeignKey(x => x.DeliveryModeId).OnDelete(DeleteBehavior.NoAction);
        students.ToTable(t => t.HasCheckConstraint("CK_Students_Status", "[Status] BETWEEN 1 AND 4"));

        var lecturers = Table<Lecturer>(model, "lecturer", "Lecturers");
        lecturers.Property(x => x.LecturerCode).HasMaxLength(20).IsUnicode(false);
        lecturers.Property(x => x.FullName).HasMaxLength(100);
        lecturers.Property(x => x.Email).HasMaxLength(254);
        lecturers.Property(x => x.Phone).HasMaxLength(20).IsUnicode(false);
        lecturers.HasIndex(x => x.LecturerCode).IsUnique().HasFilter("[IsDeleted] = 0");
        lecturers.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.NoAction);

        var lecturerCourses = Table<LecturerCourse>(model, "lecturer", "LecturerCourses");
        lecturerCourses.HasIndex(x => new { x.LecturerId, x.CourseId }).IsUnique().HasFilter("[IsDeleted] = 0");
        lecturerCourses.HasOne<Lecturer>().WithMany().HasForeignKey(x => x.LecturerId).OnDelete(DeleteBehavior.NoAction);
        lecturerCourses.HasOne<Course>().WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.NoAction);

        var periods = Table<Period>(model, "timetable", "Periods");
        periods.Property(x => x.StartTime).HasPrecision(0);
        periods.Property(x => x.EndTime).HasPrecision(0);
        periods.HasIndex(x => x.PeriodNo).IsUnique().HasFilter("[IsDeleted] = 0");
        periods.ToTable(t => t.HasCheckConstraint("CK_Periods_Time", "[StartTime] < [EndTime]"));

        var timetables = Table<Timetable>(model, "timetable", "Timetables");
        timetables.Property(x => x.Note).HasMaxLength(500);
        timetables.Property(x => x.ApprovedAt).HasPrecision(0);
        timetables.Property(x => x.PublishedAt).HasPrecision(0);
        timetables.HasIndex(x => new { x.SemesterId, x.Version }).IsUnique().HasFilter("[IsDeleted] = 0");
        // At most one published version per semester, enforced by the database.
        timetables.HasIndex(x => x.SemesterId).IsUnique().HasDatabaseName("UQ_Timetables_PublishedPerSemester").HasFilter("[Status] = 3 AND [IsDeleted] = 0");
        timetables.HasOne<Semester>().WithMany().HasForeignKey(x => x.SemesterId).OnDelete(DeleteBehavior.NoAction);
        timetables.ToTable(t => t.HasCheckConstraint("CK_Timetables_Status", "[Status] BETWEEN 1 AND 4"));

        var entries = Table<TimetableEntry>(model, "timetable", "TimetableEntries");
        entries.HasIndex(x => x.TimetableId);
        entries.HasIndex(x => new { x.RoomId, x.DayOfWeek });
        entries.HasOne<Timetable>().WithMany().HasForeignKey(x => x.TimetableId).OnDelete(DeleteBehavior.NoAction);
        entries.HasOne<CourseSection>().WithMany().HasForeignKey(x => x.CourseSectionId).OnDelete(DeleteBehavior.NoAction);
        entries.HasOne<Room>().WithMany().HasForeignKey(x => x.RoomId).OnDelete(DeleteBehavior.NoAction);
        entries.ToTable(t =>
        {
            t.HasCheckConstraint("CK_TimetableEntries_Day", "[DayOfWeek] BETWEEN 1 AND 7");
            t.HasCheckConstraint("CK_TimetableEntries_Periods", "[StartPeriod] >= 1 AND [PeriodCount] >= 1");
            t.HasCheckConstraint("CK_TimetableEntries_Weeks", "[StartWeek] >= 1 AND [EndWeek] >= [StartWeek]");
        });

        var registrationPeriods = Table<RegistrationPeriod>(model, "registration", "RegistrationPeriods");
        registrationPeriods.Property(x => x.OpenAt).HasPrecision(0);
        registrationPeriods.Property(x => x.CloseAt).HasPrecision(0);
        registrationPeriods.Property(x => x.MinCredits).HasPrecision(4, 1);
        registrationPeriods.Property(x => x.MaxCredits).HasPrecision(4, 1);
        registrationPeriods.HasIndex(x => new { x.SemesterId, x.TrainingTypeId }).IsUnique().HasFilter("[IsDeleted] = 0");
        registrationPeriods.HasOne<Semester>().WithMany().HasForeignKey(x => x.SemesterId).OnDelete(DeleteBehavior.NoAction);
        registrationPeriods.HasOne<TrainingType>().WithMany().HasForeignKey(x => x.TrainingTypeId).OnDelete(DeleteBehavior.NoAction);
        registrationPeriods.ToTable(t =>
        {
            t.HasCheckConstraint("CK_RegistrationPeriods_Dates", "[OpenAt] < [CloseAt]");
            t.HasCheckConstraint("CK_RegistrationPeriods_Credits", "([MinCredits] IS NULL OR [MinCredits] >= 0) AND ([MaxCredits] IS NULL OR [MaxCredits] > 0) AND ([MinCredits] IS NULL OR [MaxCredits] IS NULL OR [MinCredits] <= [MaxCredits])");
        });

        var registrations = Table<CourseRegistration>(model, "registration", "CourseRegistrations");
        registrations.Property(x => x.RegisteredAt).HasPrecision(0);
        registrations.HasIndex(x => new { x.StudentId, x.CourseSectionId }).IsUnique()
            .HasDatabaseName("UQ_CourseRegistrations_StudentSectionActive").HasFilter("[Status] = 1 AND [IsDeleted] = 0");
        registrations.HasIndex(x => new { x.StudentId, x.RegistrationPeriodId });
        registrations.HasOne<Student>().WithMany().HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.NoAction);
        registrations.HasOne<CourseSection>().WithMany().HasForeignKey(x => x.CourseSectionId).OnDelete(DeleteBehavior.NoAction);
        registrations.HasOne<RegistrationPeriod>().WithMany().HasForeignKey(x => x.RegistrationPeriodId).OnDelete(DeleteBehavior.NoAction);
        registrations.ToTable(t => t.HasCheckConstraint("CK_CourseRegistrations_Status", "[Status] BETWEEN 1 AND 2"));

        var results = Table<CourseResult>(model, "grade", "CourseResults");
        results.Property(x => x.TotalScore).HasPrecision(4, 2);
        results.Property(x => x.PublishedAt).HasPrecision(0);
        results.HasIndex(x => x.CourseRegistrationId).IsUnique().HasFilter("[IsDeleted] = 0");
        results.HasOne<CourseRegistration>().WithMany().HasForeignKey(x => x.CourseRegistrationId).OnDelete(DeleteBehavior.NoAction);
        results.ToTable(t => t.HasCheckConstraint("CK_CourseResults_Score", "[TotalScore] IS NULL OR ([TotalScore] BETWEEN 0 AND 10)"));

        var auditLogs = Table<AuditLog>(model, "audit", "AuditLogs");
        auditLogs.Property(x => x.Action).HasMaxLength(50).IsUnicode(false);
        auditLogs.Property(x => x.EntityName).HasMaxLength(100).IsUnicode(false);
        auditLogs.Property(x => x.Detail).HasMaxLength(1000);
        auditLogs.HasIndex(x => new { x.EntityName, x.EntityId });

        var semesters = Catalog<Semester>(model, "academic", "Semesters");
        semesters.Property(x => x.AcademicYear).HasMaxLength(9).IsUnicode(false);
        semesters.ToTable(t => t.HasCheckConstraint("CK_Semesters_Dates", "[StartDate] < [EndDate]"));
    }

    private static EntityTypeBuilder<T> Catalog<T>(ModelBuilder model, string schema, string name) where T : CodedEntity
    {
        var entity = Table<T>(model, schema, name);
        entity.Property(x => x.Code).HasMaxLength(20).IsUnicode(false);
        entity.Property(x => x.Name).HasMaxLength(200);
        entity.HasIndex(x => x.Code).IsUnique().HasFilter("[IsDeleted] = 0");
        return entity;
    }

    private static EntityTypeBuilder<T> Table<T>(ModelBuilder model, string schema, string name) where T : Entity
    {
        var entity = model.Entity<T>();
        entity.ToTable(name, schema);
        entity.HasQueryFilter(x => !x.IsDeleted);
        entity.Property(x => x.CreatedAt).HasPrecision(0);
        entity.Property(x => x.UpdatedAt).HasPrecision(0);
        return entity;
    }

    public override Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        foreach (var entry in ChangeTracker.Entries<Entity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = DateTime.UtcNow;
                entry.Entity.CreatedBy = currentUser.UserId;
                continue;
            }
            if (entry.State is not (EntityState.Modified or EntityState.Deleted)) continue;
            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.IsDeleted = true;
            }
            entry.Entity.UpdatedAt = DateTime.UtcNow;
            entry.Entity.UpdatedBy = currentUser.UserId;
        }
        return base.SaveChangesAsync(ct);
    }
}
