using SAMS.AI.Domain;

namespace SAMS.AI.Application.Modules.Timetables;

/// <summary>Pure rule check over one timetable. Errors block approval and publishing; warnings do not.</summary>
public static class ConflictDetector
{
    public static string DayName(int day) => day == 7 ? "CN" : $"T{day + 1}";

    public static bool Overlap(EntryRow a, EntryRow b) =>
        a.DayOfWeek == b.DayOfWeek
        && a.StartPeriod < b.StartPeriod + b.PeriodCount && b.StartPeriod < a.StartPeriod + a.PeriodCount
        && a.StartWeek <= b.EndWeek && b.StartWeek <= a.EndWeek;

    public static List<ConflictDto> Detect(IReadOnlyList<EntryRow> rows, IReadOnlyList<SectionRef> sections)
    {
        var found = new List<ConflictDto>();
        Clashes(rows.GroupBy(r => (int?)r.RoomId), ConflictKind.RoomClash, (a, b) => $"Trùng phòng {a.RoomCode}: lớp {a.SectionCode} và lớp {b.SectionCode}, {When(a)}", found);
        Clashes(rows.Where(r => r.LecturerId is not null).GroupBy(r => r.LecturerId),
            ConflictKind.LecturerClash, (a, b) => $"Trùng giảng viên {a.LecturerName}: lớp {a.SectionCode} và lớp {b.SectionCode}, {When(a)}", found);

        foreach (var r in rows)
        {
            if (r.RoomCapacity < r.MaxStudents)
                Add(found, ConflictKind.RoomCapacity, $"Phòng {r.RoomCode} chứa {r.RoomCapacity} chỗ, lớp {r.SectionCode} cần {r.MaxStudents}.", r);
            if (r.RequiredRoomTypeId is not null && r.RequiredRoomTypeId != r.RoomTypeId)
                Add(found, ConflictKind.RoomType, $"Phòng {r.RoomCode} không đúng loại phòng mà học phần {r.CourseCode} yêu cầu.", r);
            if (r.RoomStatus != RoomStatus.Active)
                Add(found, ConflictKind.RoomUnavailable, $"Phòng {r.RoomCode} hiện không sử dụng được.", r);
            if (r.SectionStatus == SectionStatus.Cancelled)
                Add(found, ConflictKind.CancelledSection, $"Lớp {r.SectionCode} đã hủy nhưng vẫn còn lịch.", r);
        }

        foreach (var g in rows.GroupBy(r => r.SectionId))
        {
            var required = g.First().CoursePeriods;
            var scheduled = g.Sum(r => r.PeriodCount * (r.EndWeek - r.StartWeek + 1));
            if (scheduled != required)
                found.Add(new(ConflictKind.PeriodsMismatch, ConflictSeverity.Warning,
                    $"Lớp {g.First().SectionCode}: đã xếp {scheduled} tiết, học phần {g.First().CourseCode} có {required} tiết.", g.Select(r => r.EntryId).ToList(), g.Key));
        }

        var scheduledSections = rows.Select(r => r.SectionId).ToHashSet();
        foreach (var s in sections.Where(s => !scheduledSections.Contains(s.Id)))
            found.Add(new(ConflictKind.Unscheduled, ConflictSeverity.Warning, $"Lớp {s.Code} chưa có lịch.", [], s.Id));
        return found;
    }

    private static string When(EntryRow r) => $"{DayName(r.DayOfWeek)} tiết {r.StartPeriod}–{r.StartPeriod + r.PeriodCount - 1}";

    private static void Add(List<ConflictDto> found, ConflictKind kind, string message, EntryRow r) =>
        found.Add(new(kind, ConflictSeverity.Error, message, [r.EntryId], r.SectionId));

    private static void Clashes<TKey>(IEnumerable<IGrouping<TKey, EntryRow>> groups, ConflictKind kind, Func<EntryRow, EntryRow, string> message, List<ConflictDto> found)
    {
        foreach (var group in groups)
        {
            var list = group.ToList();
            for (var i = 0; i < list.Count; i++)
                for (var j = i + 1; j < list.Count; j++)
                    if (Overlap(list[i], list[j]))
                        found.Add(new(kind, ConflictSeverity.Error, message(list[i], list[j]), [list[i].EntryId, list[j].EntryId], null));
        }
    }
}
