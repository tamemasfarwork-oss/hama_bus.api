using Application.IRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.Trips.Query.GetActiveTrips;

// ينفذ طلب جلب الرحلات الجارية: كل رحلة InProgress مع آخر موقع مسجّل لها
public class GetActiveTripsHandler : IRequestHandler<GetActiveTripsQuery, List<ActiveTripDto>>
{
    // الاتصال بالداتا بيس عبر الواجهة
    private readonly IAppDbContext _context;

    public GetActiveTripsHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ActiveTripDto>> Handle(GetActiveTripsQuery query, CancellationToken ct)
    {
        // الرحلات الجارية فقط
        var trips = _context.Trips
            .AsNoTracking()                          // قراءة فقط، بدون تتبع التغييرات (أسرع)
            .Where(t => t.Status == "InProgress");

        // فلترة بالخط إذا أُرسل (خط غير موجود يرجع قائمة فارغة)
        if (query.RouteId != null)
            trips = trips.Where(t => t.RouteId == query.RouteId);

        return await trips
            .OrderBy(t => t.TripId)
            .Select(t => new
            {
                Trip = t,
                // آخر موقع لهذه الرحلة (الأحدث أولاً)
                Last = t.BusLocations
                    .OrderByDescending(l => l.RecordedAt)
                    .FirstOrDefault()
            })
            .Select(x => new ActiveTripDto(
                x.Trip.TripId,
                x.Trip.BusId,
                x.Trip.Bus.PlateNumber,
                x.Trip.RouteId,
                x.Trip.Route.RouteName,
                x.Trip.Direction,
                x.Last != null ? x.Last.Latitude : (decimal?)null,
                x.Last != null ? x.Last.Longitude : (decimal?)null,
                x.Last != null ? x.Last.Speed : null,
                x.Last != null ? x.Last.RecordedAt : (DateTime?)null,
                x.Trip.StartTime,
                x.Trip.Route.EstimatedDuration))
            .ToListAsync(ct);
    }
}
