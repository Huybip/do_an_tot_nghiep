using SAMS.AI.Application;
using SAMS.AI.Application.Modules.Timetables;
using SAMS.AI.Domain;

namespace SAMS.AI.Application.Tests;

public class TimetableTests
{
    private static EntryRow Row(int id, int section = 1, int? lecturer = 1, int room = 1, int day = 1, int start = 1, int count = 3,
        int weeks1 = 1, int weeks2 = 10, int capacity = 60, int max = 40) =>
        new(id, section, $"S{section}", SectionStatus.Open, 1, "C1", "Course", count * (weeks2 - weeks1 + 1), null, max, lecturer, lecturer is null ? null : "L",
            room, $"R{room}", capacity, RoomStatus.Active, 1, day, start, count, weeks1, weeks2);

    private static List<ConflictDto> Errors(params EntryRow[] rows) =>
        ConflictDetector.Detect(rows, []).Where(c => c.Severity == ConflictSeverity.Error).ToList();

    [Fact]
    public void Same_room_overlapping_in_time_is_a_clash() =>
        Assert.Contains(Errors(Row(1, 1, 1, room: 1, start: 1), Row(2, 2, 2, room: 1, start: 3)), c => c.Kind == ConflictKind.RoomClash);

    [Fact]
    public void Same_room_in_different_weeks_is_not_a_clash() =>
        Assert.Empty(Errors(Row(1, 1, 1, weeks1: 1, weeks2: 5, count: 3), Row(2, 2, 2, weeks1: 6, weeks2: 10, count: 3)));

    [Fact]
    public void Same_lecturer_in_two_rooms_at_once_is_a_clash() =>
        Assert.Contains(Errors(Row(1, 1, 1, room: 1), Row(2, 2, 1, room: 2)), c => c.Kind == ConflictKind.LecturerClash);

    [Fact]
    public void Room_smaller_than_the_class_is_an_error() =>
        Assert.Contains(Errors(Row(1, capacity: 30, max: 40)), c => c.Kind == ConflictKind.RoomCapacity);

    [Fact]
    public void Section_without_entries_is_only_a_warning()
    {
        var found = ConflictDetector.Detect([], [new(7, "S7")]);
        Assert.Single(found);
        Assert.Equal(ConflictSeverity.Warning, found[0].Severity);
    }

    [Fact]
    public async Task Period_numbers_must_be_contiguous()
    {
        var items = new List<PeriodDto> { new(1, new(7, 0), new(7, 45)), new(3, new(8, 0), new(8, 45)) };
        var error = await Assert.ThrowsAsync<AppException>(() => new PeriodService(new FakePeriods()).ReplaceAsync(items, default));
        Assert.Equal(422, error.Status);
    }

    private class FakePeriods : IPeriodRepository
    {
        public Task<List<PeriodDto>> GetAllAsync(CancellationToken ct) => throw new NotSupportedException();
        public Task<int> MaxUsedPeriodAsync(CancellationToken ct) => Task.FromResult(0);
        public Task ReplaceAsync(IReadOnlyList<PeriodDto> items, CancellationToken ct) => throw new NotSupportedException();
    }
}
