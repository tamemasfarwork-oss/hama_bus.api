using MediatR;

namespace Application.Featrues.Routes.Command;

// طلب إضافة خط جديد، يرجع رقم الخط (RouteId) بعد الحفظ
// RouteCode: كود الخط (فريد) | RouteName: اسم الخط | StartPoint/EndPoint: نقطة البداية والنهاية
// EstimatedDuration: المدة التقديرية | IsActive: هل الخط فعّال (الافتراضي true)
// Direction: نوع الخط، Circular (دائري) أو TwoWay (ذهاب وإياب)
// EndPoint: إجباري للخط TwoWay، واختياري للدائري (إذا تُرك فارغاً يأخذ قيمة StartPoint)
public record CreateRouteCommand(
    string RouteCode,
    string RouteName,
    string StartPoint,
    string? EndPoint,
    int EstimatedDuration,
    string Direction,
    bool IsActive = true) : IRequest<int>;
