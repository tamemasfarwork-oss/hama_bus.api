using MediatR;

namespace Application.Featrues.Crowding.Command.LogCrowding;

// طلب تسجيل مستوى الزحمة (السائق يختار مستوى من 1 إلى 5)
// ClientId: معرّف يولّده التطبيق لمنع التكرار عند إعادة الإرسال (مهم للأوفلاين)
// TripId: الرحلة | Crowding: رقم المستوى (من جدول CROWDING_LEVELS) | StopId: محطة التقييم (اختيارية)
// RecordedAt: وقت الضغط على جهاز السائق (UTC)، إذا تُرك فارغاً نستخدم وقت وصول الطلب
public record LogCrowdingCommand(
    Guid ClientId,
    int TripId,
    int Crowding,
    int? StopId = null,
    DateTime? RecordedAt = null) : IRequest<LogCrowdingResult>;

// نتيجة التسجيل: رقم السجل، وهل كان مسجّلاً مسبقاً (إرسال مكرر يُعتبر نجاحاً)
public record LogCrowdingResult(int LogId, bool AlreadyRecorded);
