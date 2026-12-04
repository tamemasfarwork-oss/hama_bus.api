namespace Application.Featrues.Trips.Query.GetActiveTrips;

// الشكل الذي نرجعه للمواطن: رحلة جارية مع آخر موقع معروف للباص
// Latitude/Longitude/Speed/LastUpdate: فارغة إذا لم يصل أي موقع للرحلة بعد
// StartTime + EstimatedDuration (بالدقائق): يستخدمها التطبيق لحساب موقع تقديري عند انقطاع النت
public record ActiveTripDto(
    int TripId,
    int BusId,
    string PlateNumber,
    int RouteId,
    string RouteName,
    string? Direction,
    decimal? Latitude,
    decimal? Longitude,
    double? Speed,
    DateTime? LastUpdate,
    DateTime StartTime,
    int EstimatedDuration);
