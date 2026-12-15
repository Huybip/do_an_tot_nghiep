# DATABASE_DESIGN.md – SAMS AI

**Trạng thái: Draft – chờ duyệt.** Viết theo các phương án đã chốt (DEC-012 đến DEC-029); nội dung chi tiết chờ duyệt.

Tuân theo `DB_CONVENTIONS.md`. Mọi bảng có `Id`; cột audit, `IsDeleted`, `RowVersion` áp dụng theo mục 5 của quy ước và không liệt kê lại.

## 1. ERD lõi

```mermaid
erDiagram
    Majors ||--o{ Curriculums : has
    Curriculums ||--o{ CurriculumCourses : includes
    Courses ||--o{ CurriculumCourses : appears_in
    Courses ||--o{ CoursePrerequisites : requires
    Curriculums ||--o{ Students : followed_by
    Courses ||--o{ CourseSections : opened_as
    Semesters ||--o{ CourseSections : contains
    Lecturers |o--o{ CourseSections : teaches
    Students ||--o{ CourseRegistrations : makes
    CourseSections ||--o{ CourseRegistrations : receives
    CourseSections ||--o{ TimetableEntries : scheduled
    Rooms ||--o{ TimetableEntries : hosts
    Timetables ||--o{ TimetableEntries : contains
    CourseRegistrations ||--o{ Grades : earns
```

## 2. Bảng

`*` là cột cho phép NULL. `learner.Students.UserId` là liên kết tùy chọn để cổng người học xác định hồ sơ từ tài khoản đăng nhập.

| Schema.Bảng | Cột chính | Ràng buộc |
|---|---|---|
| auth.Users | UserName, Email*, PasswordHash, IsActive | UQ UserName; UQ Email khi có |
| auth.Roles, auth.Permissions | Code, Name | UQ Code |
| auth.UserRoles | UserId, RoleId, DepartmentId* | UQ ba cột |
| auth.RolePermissions | RoleId, PermissionId | UQ cặp |
| auth.RefreshTokens | UserId, TokenHash, ExpiresAt, RevokedAt* | UQ TokenHash |
| org.Departments | Code, Name, Type, ParentId* | UQ Code |
| org.Majors | Code, Name, DepartmentId, ParentMajorId* | UQ Code |
| academic.EducationLevels, TrainingTypes, DeliveryModes | Code, Name | UQ Code |
| academic.Cohorts | Code, Name, AdmissionYear | UQ Code; CK năm 1990–2100 |
| academic.Semesters | Code, Name, AcademicYear, StartDate, EndDate | CK StartDate < EndDate |
| academic.Courses | Code, Name, Credits, TheoryPeriods, PracticePeriods, RequiredRoomTypeId* | UQ Code; CK Credits > 0 |
| academic.CoursePrerequisites | CourseId, RequiredCourseId, Type | UQ ba cột; CK hai học phần khác nhau |
| academic.Curriculums | MajorId, CohortId, EducationLevelId, TrainingTypeId, Version, RequiredCredits, Status | UQ năm cột đầu |
| academic.CurriculumCourses | CurriculumId, CourseId, IsRequired, ElectiveGroup*, SuggestedTerm* | UQ cặp |
| learner.AdministrativeClasses | Code, Name, CohortId, MajorId | UQ Code |
| learner.Students | UserId*, StudentCode, FullName, DateOfBirth, Email*, Phone*, CurriculumId, ClassId*, DeliveryModeId, Status | UQ UserId khi có, UQ StudentCode; CK Status 1–4 |
| lecturer.Lecturers | LecturerCode, FullName, Email*, Phone*, DepartmentId, IsActive | UQ LecturerCode (cột UserId thêm khi làm cổng giảng viên) |
| lecturer.LecturerCourses | LecturerId, CourseId | UQ cặp |
| lecturer.Unavailabilities | LecturerId, SemesterId, DayOfWeek, Period | UQ bốn cột |
| facility.RoomTypes | Code, Name | UQ Code |
| facility.Rooms | Code, Name, Building, RoomTypeId, Capacity, Status | UQ Code; CK Capacity > 0; CK Status 1–3 |
| academic.CourseSections | Code, CourseId, SemesterId, LecturerId*, MaxStudents, RegisteredCount, Status, CancelReason*, RowVersion | UQ (SemesterId, Code); CK 0 ≤ RegisteredCount ≤ MaxStudents; CK Status 1–4 |
| registration.RegistrationPeriods | SemesterId, OpenAt, CloseAt, MinCredits*, MaxCredits*, TrainingTypeId* | CK OpenAt < CloseAt; cấu hình mặc định hệ chính quy: 14–25 tín chỉ |
| registration.CourseRegistrations | StudentId, CourseSectionId, RegistrationPeriodId*, Status, RegisteredAt | UQ (StudentId, CourseSectionId) khi chưa hủy |
| timetable.Timetables | SemesterId, Version, Status, Note*, ApprovedBy*, ApprovedAt*, PublishedAt* | UQ (SemesterId, Version); UQ một bản đã công bố mỗi học kỳ; CK Status 1–4 |
| timetable.TimetableEntries | TimetableId, CourseSectionId, RoomId, DayOfWeek, StartPeriod, PeriodCount, StartWeek, EndWeek | CK khoảng tiết và tuần |
| grade.GradeComponents | CourseSectionId, Name, Weight | Tổng Weight = 100 (kiểm ở Application) |
| grade.Grades | CourseRegistrationId, GradeComponentId, Score* | UQ cặp; CK 0–10 |
| grade.CourseResults | CourseRegistrationId, TotalScore, IsPassed, PublishedAt* | UQ CourseRegistrationId |
| academic.CourseSyllabi | CourseId, Version, Content | UQ (CourseId, Version) |
| academic.TeachingPlans | SemesterId, CourseId, CohortId, ExpectedStudents | UQ ba cột đầu |
| timetable.Periods | PeriodNo, StartTime, EndTime | UQ PeriodNo |
| lecturer.Preferences | LecturerId, SemesterId, DayOfWeek, Period, Weight | UQ bốn cột đầu |
| facility.RoomEquipment | RoomId, Name, Quantity, Status | UQ (RoomId, Name); CK Quantity > 0; CK Status 1–2 |
| learner.AdvisingNotes | StudentId, AdvisorUserId, Content, At | |
| audit.Settings | Key, Value | UQ Key |
| ai.SchedulingRuns | SemesterId, ConstraintsJson, Status, ResultJson*, ModelVersion | |
| ai.KnowledgeDocuments | Title, SourcePath, AccessScope, Version | |
| ai.ChatConversations, ai.ChatMessages | UserId, Role, Content, SourcesJson* | |
| audit.AuditLogs | Action, EntityName, EntityId, Detail* (người làm và thời điểm lấy từ CreatedBy, CreatedAt) | Chỉ thêm |

## 3. Quy tắc cần chú ý

- Trùng phòng, giảng viên, người học là kiểm tra giao nhau theo thứ, tiết và tuần: làm ở Application, không chỉ bằng UNIQUE.
- Giữ chỗ bằng một lệnh `UPDATE ... SET RegisteredCount += 1 WHERE Id = @id AND RegisteredCount < MaxStudents` trong cùng transaction với việc thêm đăng ký.
- Thang điểm 0–10 là giả định, cần đối chiếu quy chế.
- `RegisteredCount` chỉ module đăng ký được tăng, bằng một lệnh UPDATE có điều kiện; `RowVersion` chặn ghi đè khi hai người sửa cùng lúc. Phòng học được gán ở thời khóa biểu, không gán ở lớp học phần.
- Chương trình đã duyệt không sửa; muốn đổi thì tạo phiên bản mới. Tín chỉ yêu cầu không được vượt tổng tín chỉ học phần khi duyệt (đề xuất, OPEN-019).
- Quy tắc thời khóa biểu: trùng phòng và trùng giảng viên (cùng thứ, giao nhau về tiết và tuần), phòng không đủ chỗ, sai loại phòng, phòng không dùng được, lớp đã hủy còn lịch là **lỗi** chặn duyệt; thiếu hoặc thừa tiết so với học phần, lớp chưa có lịch là **cảnh báo**. Tuần 1 là tuần chứa ngày bắt đầu học kỳ; thứ 1 là thứ Hai.
- Xóa mềm không kích hoạt khóa ngoại: kiểm tra bản ghi còn được tham chiếu ở Application trước khi xóa.
- Điểm quy đổi, GPA và lưu vector chưa thiết kế.
