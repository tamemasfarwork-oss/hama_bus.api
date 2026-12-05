using Application.IRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.Stops.Query.SearchStops;

// ينفذ البحث عن المحطات في الداتا بيس
public class SearchStopsHandler : IRequestHandler<SearchStopsQuery, List<SearchStopDto>>
{
    // أقصى عدد نتائج نرجعه (الخيارات المقترحة تحت مربع البحث)
    private const int MaxResults = 20;

    // الاتصال بالداتا بيس عبر الواجهة
    private readonly IAppDbContext _context;

    public SearchStopsHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<SearchStopDto>> Handle(SearchStopsQuery query, CancellationToken ct)
    {
        // مربع البحث فاضي: ما في شي نبحث عنه، نرجع قائمة فاضية
        var term = query.Term?.Trim();
        if (string.IsNullOrEmpty(term))
            return new List<SearchStopDto>();

        return await _context.Stops
            .AsNoTracking()                                                          // قراءة فقط (أسرع)
            .Where(s => s.StopName.Contains(term)
                     || (s.Aliases != null && s.Aliases.Contains(term)))             // الاسم أو الأسماء البديلة تحتوي النص
            .OrderBy(s => s.StopName)                                                // ترتيب أبجدي باسم المحطة
            .Take(MaxResults)
            .Select(s => new SearchStopDto(                                          // نختار الحقول الأربعة فقط
                s.StopId,
                s.StopName,
                s.Latitude,
                s.Longitude))
            .ToListAsync(ct);
    }
}
