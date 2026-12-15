using System.ComponentModel.DataAnnotations;
using SAMS.AI.Domain;

namespace SAMS.AI.Application.Modules.Timetables;

public enum ConflictKind { RoomClash = 1, LecturerClash = 2, RoomCapacity = 3, RoomType = 4, RoomUnavailable = 5, CancelledSection = 6, PeriodsMismatch = 7, Unscheduled = 8 }
public enum ConflictSeverity { Error = 1, Warning = 2 }

public record ConflictDto(ConflictKind Kind, ConflictSeverity Severity, string Message, List<int> EntryIds, int? SectionId);

public record PeriodDto(int PeriodNo, TimeOnly StartTime, TimeOnly EndTime);

public record TimetableDto(int Id, int SemesterId, int Version, TimetableStatus Status, string? Note, DateTime? ApprovedAt, DateTime? PublishedAt, int EntryCount);

public record EntryDto(int Id, int SectionId, string SectionCode, int CourseId, string CourseCode, string CourseName, int? LecturerId, string? LecturerName,
    int RoomId, string RoomCode, int DayOfWeek, int StartPeriod, int PeriodCount, int StartWeek, int EndWeek);

public record TimetableDetailDto(TimetableDto Timetable, int TotalWeeks, List<EntryDto> Entries, List<ConflictDto> Conflicts);
public record EntrySaveResult(EntryDto Entry, List<ConflictDto> Conflicts);

public record EntryRequest(
    [Range(1, int.MaxValue)] int SectionId, [Range(1, int.MaxValue)] int RoomId, [Range(1, 7)] int DayOfWeek,
    [Range(1, 30)] int StartPeriod, [Range(1, 15)] int PeriodCount, [Range(1, 60)] int StartWeek, [Range(1, 60)] int EndWeek);

public record CreateTimetableRequest([Range(1, int.MaxValue)] int SemesterId, int? CopyFromId, [MaxLength(500)] string? Note);

public record AuditEntryDto(DateTime At, string? UserName, string Action, string? Detail);

/// <summary>One timetable entry joined with the section, course, room and lecturer data the rules need.</summary>
public record EntryRow(int EntryId, int SectionId, string SectionCode, SectionStatus SectionStatus, int CourseId, string CourseCode, string CourseName,
    int CoursePeriods, int? RequiredRoomTypeId, int MaxStudents, int? LecturerId, string? LecturerName,
    int RoomId, string RoomCode, int RoomCapacity, RoomStatus RoomStatus, int RoomTypeId,
    int DayOfWeek, int StartPeriod, int PeriodCount, int StartWeek, int EndWeek);

public record SectionRef(int Id, string Code);

public interface IAuditLog
{
    /// <summary>Staged with the caller's next SaveAsync, so the log and the change commit together.</summary>
    void Add(string action, string entityName, int entityId, string? detail);
    Task<List<AuditEntryDto>> GetAsync(string entityName, int entityId, CancellationToken ct);
}

public interface IPeriodRepository
{
    Task<List<PeriodDto>> GetAllAsync(CancellationToken ct);
    Task<int> MaxUsedPeriodAsync(CancellationToken ct);
    /// <summary>Replaces the whole schedule and saves.</summary>
    Task ReplaceAsync(IReadOnlyList<PeriodDto> items, CancellationToken ct);
}

public interface ITimetableRepository
{
    Task<List<Timetable>> SearchAsync(int? semesterId, bool publishedOnly, CancellationToken ct);
    Task<Timetable?> FindAsync(int id, CancellationToken ct);
    Task<Timetable?> FindPublishedAsync(int semesterId, CancellationToken ct);
    Task<int> NextVersionAsync(int semesterId, CancellationToken ct);
    Task<Dictionary<int, int>> CountEntriesAsync(IReadOnlyCollection<int> timetableIds, CancellationToken ct);
    Task<List<EntryRow>> GetRowsAsync(int timetableId, CancellationToken ct);
    Task<List<SectionRef>> GetSectionsAsync(int semesterId, CancellationToken ct);
    Task<TimetableEntry?> FindEntryAsync(int entryId, CancellationToken ct);
    Task CopyEntriesAsync(int fromId, int toId, CancellationToken ct);
    Task RemoveEntriesAsync(int timetableId, CancellationToken ct);
    void Add(Timetable timetable);
    void Remove(Timetable timetable);
    void AddEntry(TimetableEntry entry);
    void RemoveEntry(TimetableEntry entry);
    Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken ct);
    Task SaveAsync(CancellationToken ct);
}
