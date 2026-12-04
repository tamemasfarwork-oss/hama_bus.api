using MediatR;

namespace Application.Featrues.Trips.Command.EndTrip;

// طلب إنهاء رحلة (زر "إنهاء الرحلة" عند السائق)
// TripId: رقم الرحلة الجارية المراد إنهاؤها
public record EndTripCommand(int TripId) : IRequest<EndTripResult>;

// نتيجة إنهاء الرحلة: رقمها وحالتها ووقت الانتهاء ومدتها الفعلية بالدقائق
public record EndTripResult(
    int TripId,
    string Status,
    DateTime EndTime,
    int DurationMinutes);
