using Application.IRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.Stops.Query;

// ينفذ طلب جلب المحطات من الداتا بيس
public class GetStopsHandler : IRequestHandler<GetStopsQuery, List<StopDto>>
{
    // الاتصال بالداتا بيس عبر الواجهة
    private readonly IAppDbContext _context;

    public GetStopsHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<StopDto>> Handle(GetStopsQuery query, CancellationToken ct)
    {
        return await _context.Stops
            .AsNoTracking()                 // قراءة فقط، بدون تتبع التغييرات (أسرع)
            .OrderBy(s => s.StopId)         // ترتيب حسب رقم المحطة
            .Select(s => new StopDto(       // تحويل الكيان إلى DTO
                s.StopId,
                s.StopName,
                s.Latitude,
                s.Longitude,
                s.Aliases))
            .ToListAsync(ct);               // تنفيذ الاستعلام على الداتا بيس
    }
}
