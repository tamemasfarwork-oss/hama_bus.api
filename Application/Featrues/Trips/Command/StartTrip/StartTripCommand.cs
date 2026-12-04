using MediatR;

namespace Application.Featrues.Trips.Command.StartTrip;

// طلب بدء رحلة (زر "بدء الرحلة" عند السائق)
// DriverId: رقم السائق | BusId: الباص الذي اختاره | RouteId: الخط الذي اختاره
// Direction: اختياري، للخط TwoWay فقط (Forward / Return). إذا تُرك فارغاً يحسبه السيرفر تلقائياً
public record StartTripCommand(
    int DriverId,
    int BusId,
    int RouteId,
    string? Direction = null) : IRequest<StartTripResult>;

// نتيجة بدء الرحلة: رقم الرحلة واتجاهها (فارغ للخط الدائري) ووقت البدء
public record StartTripResult(
    int TripId,
    string? Direction,
    DateTime StartTime);
