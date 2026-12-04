using MediatR;

namespace Application.Featrues.RouteStops.Command;

// طلب ربط محطة بخط، يرجع رقم السجل (RouteStopsId) بعد الحفظ
// RouteId: رقم الخط | StopId: رقم المحطة | StopOrder: ترتيب المحطة في الخط (يحدده المستخدم، يبدأ من 1)
public record CreateRouteStopCommand(
    int RouteId,
    int StopId,
    int StopOrder) : IRequest<int>;
