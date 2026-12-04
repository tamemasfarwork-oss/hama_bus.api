namespace Application.Featrues.RouteStops.Query;

// محطة داخل خط معين، مع إحداثياتها ليعرضها الفرونت على الخريطة
public record RouteStopDto(
    int RouteStopsId,
    int StopId,
    string StopName,
    int StopOrder,
    decimal Latitude,
    decimal Longitude);
