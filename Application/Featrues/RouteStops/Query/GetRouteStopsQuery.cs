using MediatR;

namespace Application.Featrues.RouteStops.Query;

// طلب جلب محطات خط معين مرتبة حسب StopOrder
// RouteId: رقم الخط المطلوب
public record GetRouteStopsQuery(int RouteId) : IRequest<List<RouteStopDto>>;
