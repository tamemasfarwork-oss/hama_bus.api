using MediatR;

namespace Application.Featrues.Stops.Command;

// طلب إضافة محطة توقف جديدة، يرجع رقم المحطة (StopId) بعد الحفظ
// StopName: اسم المحطة | Latitude/Longitude: الإحداثيات | Aliases: أسماء بديلة للمحطة (اختياري)
public record CreateStopCommand(
    string StopName,
    decimal Latitude,
    decimal Longitude,
    string? Aliases = null) : IRequest<int>;
