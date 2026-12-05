namespace Application.Featrues.Routes.Query.SearchRoutes;

// الشكل المختصر لنتيجة البحث عن الخطوط (يكفي لعرض الخيارات تحت مربع البحث)
public record SearchRouteDto(
    int RouteId,
    string RouteCode,
    string RouteName);
