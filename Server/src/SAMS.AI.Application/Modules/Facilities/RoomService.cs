using System.ComponentModel.DataAnnotations;
using SAMS.AI.Application.Modules.Catalogs;
using SAMS.AI.Domain;

namespace SAMS.AI.Application.Modules.Facilities;

public record EquipmentDto([Required, MaxLength(100)] string Name, [Range(1, 1000)] int Quantity, [EnumDataType(typeof(EquipmentStatus))] EquipmentStatus Status);

public record RoomRequest(
    [Required, MaxLength(20)] string Code,
    [Required, MaxLength(200)] string Name,
    [Required, MaxLength(100)] string Building,
    [Range(1, int.MaxValue)] int RoomTypeId,
    [Range(1, 2000)] int Capacity,
    [EnumDataType(typeof(RoomStatus))] RoomStatus Status,
    [Required] List<EquipmentDto> Equipment);

public record RoomDto(int Id, string Code, string Name, string Building, int RoomTypeId, int Capacity, RoomStatus Status, List<EquipmentDto> Equipment);

public interface IRoomRepository
{
    Task<(List<Room> Items, int Total)> SearchAsync(string? search, int? roomTypeId, RoomStatus? status, int page, int pageSize, CancellationToken ct);
    Task<Room?> FindAsync(int id, CancellationToken ct);
    Task<bool> CodeExistsAsync(string code, int? exceptId, CancellationToken ct);
    Task<bool> IsUsedAsync(int roomId, CancellationToken ct);
    Task<Dictionary<int, List<EquipmentDto>>> GetEquipmentAsync(IReadOnlyCollection<int> roomIds, CancellationToken ct);
    Task SetEquipmentAsync(int roomId, IReadOnlyCollection<EquipmentDto> items, CancellationToken ct);
    void Add(Room room);
    void Remove(Room room);
    Task SaveAsync(CancellationToken ct);
}

public class RoomService(IRoomRepository rooms, IRepository<RoomType> roomTypes)
{
    public async Task<PagedResult<RoomDto>> SearchAsync(string? search, int? roomTypeId, RoomStatus? status, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Clamp(page, 1, 100_000);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var (items, total) = await rooms.SearchAsync(search?.Trim(), roomTypeId, status, page, pageSize, ct);
        var equipment = await rooms.GetEquipmentAsync(items.Select(x => x.Id).ToList(), ct);
        return new(items.Select(r => Map(r, equipment.GetValueOrDefault(r.Id) ?? [])).ToList(), page, pageSize, total);
    }

    public async Task<RoomDto> SaveAsync(int? id, RoomRequest r, CancellationToken ct)
    {
        Room room;
        if (id is int existing) room = await rooms.FindAsync(existing, ct) ?? throw new AppException(404, "Không tìm thấy phòng.");
        else room = new Room();

        var code = r.Code.Trim().ToUpperInvariant();
        if (await rooms.CodeExistsAsync(code, id, ct)) throw new AppException(409, "Mã phòng đã tồn tại.", "code");
        if (await roomTypes.FindAsync(r.RoomTypeId, ct) is null) throw new AppException(422, "Không tìm thấy loại phòng.", "roomTypeId");
        var equipment = r.Equipment.Select(e => e with { Name = e.Name.Trim() }).ToList();
        if (equipment.Select(e => e.Name.ToLowerInvariant()).Distinct().Count() != equipment.Count)
            throw new AppException(422, "Tên thiết bị bị trùng.", "equipment");

        room.Code = code;
        room.Name = r.Name.Trim();
        room.Building = r.Building.Trim();
        room.RoomTypeId = r.RoomTypeId;
        room.Capacity = r.Capacity;
        room.Status = r.Status;
        if (id is null) rooms.Add(room);
        await rooms.SaveAsync(ct);
        await rooms.SetEquipmentAsync(room.Id, equipment, ct);
        await rooms.SaveAsync(ct);
        return Map(room, equipment);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var room = await rooms.FindAsync(id, ct) ?? throw new AppException(404, "Không tìm thấy phòng.");
        if (await rooms.IsUsedAsync(id, ct)) throw new AppException(422, "Phòng đang có trong thời khóa biểu.");
        await rooms.SetEquipmentAsync(id, [], ct);
        rooms.Remove(room);
        await rooms.SaveAsync(ct);
    }

    private static RoomDto Map(Room r, List<EquipmentDto> equipment) =>
        new(r.Id, r.Code, r.Name, r.Building, r.RoomTypeId, r.Capacity, r.Status, equipment);
}
