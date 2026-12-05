namespace Application.Featrues.Stops.Query.SearchStops;

// الشكل المختصر لنتيجة البحث عن المحطات (الاسم والإحداثيات لعرض المحطة على الخريطة)
public record SearchStopDto(
    int StopId,
    string StopName,
    decimal Latitude,
    decimal Longitude);
