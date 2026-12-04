namespace Application.Featrues.Routes.Query;

// الشكل الذي نرجعه للـ API (record بدل إرجاع كيان الداتا بيس مباشرة)
public record RouteDto(
    int RouteId,
    string RouteCode,
    string RouteName,
    string StartPoint,
    string EndPoint,
    int EstimatedDuration,
    string Direction,
    bool IsActive);
