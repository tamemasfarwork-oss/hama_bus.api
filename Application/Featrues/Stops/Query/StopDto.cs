namespace Application.Featrues.Stops.Query;

// الشكل الذي نرجعه للـ API (record بدل إرجاع كيان الداتا بيس مباشرة)
public record StopDto(
    int StopId,
    string StopName,
    decimal Latitude,
    decimal Longitude,
    string? Aliases);
