using MediatR;

namespace Application.Featrues.Trips.Query.GetActiveTrips;

// طلب جلب الرحلات الجارية مع آخر موقع لكل باص (للمواطن)
// RouteId: اختياري، إذا أُرسل نرجع باصات هذا الخط فقط، وإلا نرجع كل الباصات
public record GetActiveTripsQuery(int? RouteId = null) : IRequest<List<ActiveTripDto>>;
