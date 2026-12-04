using Application.IRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.RouteStops.Query;

// ينفذ طلب جلب محطات خط معين من الداتا بيس
public class GetRouteStopsHandler : IRequestHandler<GetRouteStopsQuery, List<RouteStopDto>>
{
    // الاتصال بالداتا بيس عبر الواجهة
    private readonly IAppDbContext _context;

    public GetRouteStopsHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<RouteStopDto>> Handle(GetRouteStopsQuery query, CancellationToken ct)
    {
        return await _context.RouteStops
            .AsNoTracking()                                   // قراءة فقط، بدون تتبع التغييرات (أسرع)
            .Where(rs => rs.RouteId == query.RouteId)         // محطات هذا الخط فقط
            .OrderBy(rs => rs.StopOrder)                      // ترتيبها كما في الخط
            .Select(rs => new RouteStopDto(                   // دمج بيانات الربط مع بيانات المحطة (الاسم والإحداثيات)
                rs.RouteStopsId,
                rs.StopId,
                rs.Stop.StopName,
                rs.StopOrder,
                rs.Stop.Latitude,
                rs.Stop.Longitude))
            .ToListAsync(ct);                                 // تنفيذ الاستعلام على الداتا بيس
    }
}
