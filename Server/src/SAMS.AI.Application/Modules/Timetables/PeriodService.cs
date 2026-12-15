namespace SAMS.AI.Application.Modules.Timetables;

public class PeriodService(IPeriodRepository periods)
{
    public Task<List<PeriodDto>> GetAsync(CancellationToken ct) => periods.GetAllAsync(ct);

    public async Task ReplaceAsync(List<PeriodDto> items, CancellationToken ct)
    {
        if (items.Count is < 1 or > 20) throw new AppException(422, "Khung giờ cần từ 1 đến 20 tiết.");
        for (var i = 0; i < items.Count; i++)
        {
            if (items[i].PeriodNo != i + 1) throw new AppException(422, "Số tiết phải liên tục, bắt đầu từ 1.");
            if (items[i].StartTime >= items[i].EndTime) throw new AppException(422, $"Tiết {i + 1}: giờ kết thúc phải sau giờ bắt đầu.");
            if (i > 0 && items[i].StartTime < items[i - 1].EndTime) throw new AppException(422, $"Tiết {i + 1} bắt đầu trước khi tiết trước kết thúc.");
        }
        if (await periods.MaxUsedPeriodAsync(ct) > items.Count)
            throw new AppException(422, "Có thời khóa biểu đang dùng tiết lớn hơn số tiết mới.");
        await periods.ReplaceAsync(items, ct);
    }
}
