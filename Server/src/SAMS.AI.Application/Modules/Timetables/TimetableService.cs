using SAMS.AI.Application.Modules.Catalogs;
using SAMS.AI.Application.Modules.Facilities;
using SAMS.AI.Application.Modules.Planning;
using SAMS.AI.Domain;

namespace SAMS.AI.Application.Modules.Timetables;

public class TimetableService(ITimetableRepository timetables, IPeriodRepository periods, ISectionRepository sections, IRoomRepository rooms,
    IRepository<Semester> semesters, IAuditLog audit, ICurrentUser currentUser)
{
    public async Task<List<TimetableDto>> SearchAsync(int? semesterId, bool publishedOnly, CancellationToken ct)
    {
        var items = await timetables.SearchAsync(semesterId, publishedOnly, ct);
        var counts = await timetables.CountEntriesAsync(items.Select(x => x.Id).ToList(), ct);
        return items.Select(t => Map(t, counts.GetValueOrDefault(t.Id))).ToList();
    }

    public async Task<TimetableDetailDto> GetAsync(int id, bool publishedOnly, CancellationToken ct)
    {
        var timetable = await timetables.FindAsync(id, ct) ?? throw new AppException(404, "Không tìm thấy thời khóa biểu.");
        if (publishedOnly && timetable.Status != TimetableStatus.Published) throw new AppException(404, "Không tìm thấy thời khóa biểu.");
        var rows = await timetables.GetRowsAsync(id, ct);
        var conflicts = timetable.Status == TimetableStatus.Published ? new List<ConflictDto>() : await ConflictsAsync(timetable, rows, ct);
        return new(Map(timetable, rows.Count), await TotalWeeksAsync(timetable.SemesterId, ct), rows.Select(ToEntry).ToList(), conflicts);
    }

    public async Task<TimetableDto> CreateAsync(CreateTimetableRequest r, CancellationToken ct)
    {
        if (await semesters.FindAsync(r.SemesterId, ct) is null) throw new AppException(422, "Không tìm thấy học kỳ.", "semesterId");
        Timetable? source = null;
        if (r.CopyFromId is int copyId)
        {
            source = await timetables.FindAsync(copyId, ct);
            if (source is null || source.SemesterId != r.SemesterId) throw new AppException(422, "Phiên bản nguồn không hợp lệ.", "copyFromId");
        }

        var timetable = new Timetable { SemesterId = r.SemesterId, Version = await timetables.NextVersionAsync(r.SemesterId, ct), Note = r.Note?.Trim() };
        timetables.Add(timetable);
        await timetables.SaveAsync(ct);
        if (source is not null) await timetables.CopyEntriesAsync(source.Id, timetable.Id, ct);
        audit.Add("timetable.create", "Timetable", timetable.Id, source is null ? "Tạo bản trống" : $"Sao chép từ phiên bản {source.Version}");
        await timetables.SaveAsync(ct);
        return Map(timetable, source is null ? 0 : (await timetables.GetRowsAsync(timetable.Id, ct)).Count);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var timetable = await RequireAsync(id, TimetableStatus.Draft, "Chỉ xóa được bản nháp.", ct);
        await timetables.RemoveEntriesAsync(id, ct);
        timetables.Remove(timetable);
        audit.Add("timetable.delete", "Timetable", id, $"Xóa phiên bản {timetable.Version}");
        await timetables.SaveAsync(ct);
    }

    public async Task<EntrySaveResult> SaveEntryAsync(int timetableId, int? entryId, EntryRequest r, CancellationToken ct)
    {
        var timetable = await RequireAsync(timetableId, TimetableStatus.Draft, "Chỉ sửa được bản nháp.", ct);
        var section = await sections.FindAsync(r.SectionId, ct) ?? throw new AppException(422, "Không tìm thấy lớp học phần.", "sectionId");
        if (section.SemesterId != timetable.SemesterId) throw new AppException(422, "Lớp thuộc học kỳ khác.", "sectionId");
        if (section.Status == SectionStatus.Cancelled) throw new AppException(422, "Lớp đã hủy, không xếp lịch.", "sectionId");
        var room = await rooms.FindAsync(r.RoomId, ct) ?? throw new AppException(422, "Không tìm thấy phòng.", "roomId");
        if (room.Status != RoomStatus.Active) throw new AppException(422, "Phòng hiện không sử dụng được.", "roomId");

        var periodCount = (await periods.GetAllAsync(ct)).Count;
        if (periodCount == 0) throw new AppException(422, "Chưa có khung giờ học. Hãy tạo khung giờ trước.");
        if (r.StartPeriod + r.PeriodCount - 1 > periodCount) throw new AppException(422, $"Chỉ có {periodCount} tiết trong ngày.", "startPeriod");
        if (r.StartWeek > r.EndWeek || r.EndWeek > await TotalWeeksAsync(timetable.SemesterId, ct))
            throw new AppException(422, "Tuần học nằm ngoài học kỳ.", "endWeek");

        TimetableEntry entry;
        if (entryId is int existing)
        {
            entry = await timetables.FindEntryAsync(existing, ct) ?? throw new AppException(404, "Không tìm thấy dòng lịch.");
            if (entry.TimetableId != timetableId) throw new AppException(404, "Không tìm thấy dòng lịch.");
        }
        else
        {
            entry = new TimetableEntry { TimetableId = timetableId };
            timetables.AddEntry(entry);
        }
        entry.CourseSectionId = r.SectionId;
        entry.RoomId = r.RoomId;
        entry.DayOfWeek = r.DayOfWeek;
        entry.StartPeriod = r.StartPeriod;
        entry.PeriodCount = r.PeriodCount;
        entry.StartWeek = r.StartWeek;
        entry.EndWeek = r.EndWeek;
        audit.Add(entryId is null ? "timetable.entry.add" : "timetable.entry.update", "Timetable", timetableId,
            $"Lớp {section.Code}, phòng {room.Code}, {ConflictDetector.DayName(r.DayOfWeek)} tiết {r.StartPeriod}–{r.StartPeriod + r.PeriodCount - 1}, tuần {r.StartWeek}–{r.EndWeek}");
        await timetables.SaveAsync(ct);

        var rows = await timetables.GetRowsAsync(timetableId, ct);
        var conflicts = (await ConflictsAsync(timetable, rows, ct)).Where(c => c.EntryIds.Contains(entry.Id)).ToList();
        return new(ToEntry(rows.First(x => x.EntryId == entry.Id)), conflicts);
    }

    public async Task DeleteEntryAsync(int timetableId, int entryId, CancellationToken ct)
    {
        await RequireAsync(timetableId, TimetableStatus.Draft, "Chỉ sửa được bản nháp.", ct);
        var entry = await timetables.FindEntryAsync(entryId, ct);
        if (entry is null || entry.TimetableId != timetableId) throw new AppException(404, "Không tìm thấy dòng lịch.");
        timetables.RemoveEntry(entry);
        audit.Add("timetable.entry.delete", "Timetable", timetableId, $"Xóa dòng lịch #{entryId}");
        await timetables.SaveAsync(ct);
    }

    public async Task<TimetableDto> ApproveAsync(int id, CancellationToken ct)
    {
        var timetable = await RequireAsync(id, TimetableStatus.Draft, "Chỉ duyệt được bản nháp.", ct);
        var rows = await RequireCleanAsync(timetable, ct);
        timetable.Status = TimetableStatus.Approved;
        timetable.ApprovedBy = currentUser.UserId;
        timetable.ApprovedAt = DateTime.UtcNow;
        audit.Add("timetable.approve", "Timetable", id, $"Duyệt phiên bản {timetable.Version}");
        await timetables.SaveAsync(ct);
        return Map(timetable, rows.Count);
    }

    public async Task<TimetableDto> ReopenAsync(int id, CancellationToken ct)
    {
        var timetable = await RequireAsync(id, TimetableStatus.Approved, "Chỉ mở lại được bản đã duyệt.", ct);
        timetable.Status = TimetableStatus.Draft;
        timetable.ApprovedBy = null;
        timetable.ApprovedAt = null;
        audit.Add("timetable.reopen", "Timetable", id, "Mở lại để sửa");
        await timetables.SaveAsync(ct);
        return Map(timetable, (await timetables.GetRowsAsync(id, ct)).Count);
    }

    public async Task<TimetableDto> PublishAsync(int id, CancellationToken ct)
    {
        var timetable = await RequireAsync(id, TimetableStatus.Approved, "Chỉ công bố được bản đã duyệt.", ct);
        var rows = await RequireCleanAsync(timetable, ct);
        var current = await timetables.FindPublishedAsync(timetable.SemesterId, ct);

        // Archive first, then publish: the database allows only one published version per semester.
        await timetables.ExecuteInTransactionAsync(async () =>
        {
            if (current is not null)
            {
                current.Status = TimetableStatus.Archived;
                audit.Add("timetable.archive", "Timetable", current.Id, $"Thay bằng phiên bản {timetable.Version}");
                await timetables.SaveAsync(ct);
            }
            timetable.Status = TimetableStatus.Published;
            timetable.PublishedAt = DateTime.UtcNow;
            audit.Add("timetable.publish", "Timetable", id, $"Công bố phiên bản {timetable.Version}");
            await timetables.SaveAsync(ct);
        }, ct);
        return Map(timetable, rows.Count);
    }

    public async Task<List<AuditEntryDto>> HistoryAsync(int id, CancellationToken ct)
    {
        _ = await timetables.FindAsync(id, ct) ?? throw new AppException(404, "Không tìm thấy thời khóa biểu.");
        return await audit.GetAsync("Timetable", id, ct);
    }

    private async Task<Timetable> RequireAsync(int id, TimetableStatus status, string message, CancellationToken ct)
    {
        var timetable = await timetables.FindAsync(id, ct) ?? throw new AppException(404, "Không tìm thấy thời khóa biểu.");
        if (timetable.Status != status) throw new AppException(422, message);
        return timetable;
    }

    private async Task<List<EntryRow>> RequireCleanAsync(Timetable timetable, CancellationToken ct)
    {
        var rows = await timetables.GetRowsAsync(timetable.Id, ct);
        if (rows.Count == 0) throw new AppException(422, "Thời khóa biểu chưa có dòng lịch nào.");
        var errors = (await ConflictsAsync(timetable, rows, ct)).Count(c => c.Severity == ConflictSeverity.Error);
        if (errors > 0) throw new AppException(422, $"Còn {errors} lỗi chưa xử lý, xem danh sách xung đột.");
        return rows;
    }

    private async Task<List<ConflictDto>> ConflictsAsync(Timetable timetable, List<EntryRow> rows, CancellationToken ct) =>
        ConflictDetector.Detect(rows, await timetables.GetSectionsAsync(timetable.SemesterId, ct));

    private async Task<int> TotalWeeksAsync(int semesterId, CancellationToken ct)
    {
        var semester = await semesters.FindAsync(semesterId, ct) ?? throw new AppException(404, "Không tìm thấy học kỳ.");
        return (semester.EndDate.DayNumber - semester.StartDate.DayNumber) / 7 + 1;
    }

    private static TimetableDto Map(Timetable t, int entryCount) => new(t.Id, t.SemesterId, t.Version, t.Status, t.Note, t.ApprovedAt, t.PublishedAt, entryCount);

    private static EntryDto ToEntry(EntryRow r) => new(r.EntryId, r.SectionId, r.SectionCode, r.CourseId, r.CourseCode, r.CourseName, r.LecturerId, r.LecturerName,
        r.RoomId, r.RoomCode, r.DayOfWeek, r.StartPeriod, r.PeriodCount, r.StartWeek, r.EndWeek);
}
