using MediatR;

namespace Application.Featrues.Trips.Command.UpdateLocation;

// طلب تحديث موقع الباص (يرسله تطبيق السائق كل بضع ثواني أثناء الرحلة)
// TripId: الرحلة الجارية | Latitude/Longitude: إحداثيات الـ GPS | Speed: السرعة (اختيارية)
// RecordedAt: وقت قراءة الموقع على جهاز السائق (UTC)، إذا تُرك فارغاً نستخدم وقت وصول الطلب
public record UpdateLocationCommand(
    int TripId,
    decimal Latitude,
    decimal Longitude,
    double? Speed = null,
    DateTime? RecordedAt = null) : IRequest;
