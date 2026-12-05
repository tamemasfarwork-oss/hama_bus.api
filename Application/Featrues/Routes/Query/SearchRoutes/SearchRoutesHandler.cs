using Application.IRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.Routes.Query.SearchRoutes;

// ينفذ البحث عن الخطوط في الداتا بيس
public class SearchRoutesHandler : IRequestHandler<SearchRoutesQuery, List<SearchRouteDto>>
{
    // أقصى عدد نتائج نرجعه (الخيارات المقترحة تحت مربع البحث)
    private const int MaxResults = 20;

    // الاتصال بالداتا بيس عبر الواجهة
    private readonly IAppDbContext _context;

    public SearchRoutesHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<SearchRouteDto>> Handle(SearchRoutesQuery query, CancellationToken ct)
    {
        // مربع البحث فاضي: ما في شي نبحث عنه، نرجع قائمة فاضية
        var term = query.Term?.Trim();
        if (string.IsNullOrEmpty(term))
            return new List<SearchRouteDto>();

        return await _context.Routes
            .AsNoTracking()                                                     // قراءة فقط (أسرع)
            .Where(r => r.RouteName.Contains(term) || r.RouteCode.Contains(term)) // اسم الخط أو كوده يحتوي النص
            .OrderBy(r => r.RouteName)                                          // ترتيب أبجدي باسم الخط
            .Take(MaxResults)
            .Select(r => new SearchRouteDto(                                    // نختار الحقول الثلاثة فقط
                r.RouteId,
                r.RouteCode,
                r.RouteName))
            .ToListAsync(ct);
    }
}
