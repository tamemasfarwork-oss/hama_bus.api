using Application.IRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.Routes.Query;

// ينفذ طلب جلب الخطوط من الداتا بيس
public class GetRoutesHandler : IRequestHandler<GetRoutesQuery, List<RouteDto>>
{
    // الاتصال بالداتا بيس عبر الواجهة
    private readonly IAppDbContext _context;

    public GetRoutesHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<RouteDto>> Handle(GetRoutesQuery query, CancellationToken ct)
    {
        return await _context.Routes
            .AsNoTracking()                 // قراءة فقط، بدون تتبع التغييرات (أسرع)
            .OrderBy(r => r.RouteId)        // ترتيب حسب رقم الخط
            .Select(r => new RouteDto(      // تحويل الكيان إلى DTO
                r.RouteId,
                r.RouteCode,
                r.RouteName,
                r.StartPoint,
                r.EndPoint,
                r.EstimatedDuration,
                r.Direction,
                r.IsActive))
            .ToListAsync(ct);               // تنفيذ الاستعلام على الداتا بيس
    }
}
