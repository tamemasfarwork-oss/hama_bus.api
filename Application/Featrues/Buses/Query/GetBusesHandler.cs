using Application.IRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.Buses.Query;

// ينفذ طلب جلب الباصات من الداتا بيس
public class GetBusesHandler : IRequestHandler<GetBusesQuery, List<BusDto>>
{
    // الاتصال بالداتا بيس عبر الواجهة
    private readonly IAppDbContext _context;

    public GetBusesHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<BusDto>> Handle(GetBusesQuery query, CancellationToken ct)
    {
        return await _context.Buses
            .AsNoTracking()                 // قراءة فقط، بدون تتبع التغييرات (أسرع)
            .OrderBy(b => b.BusId)          // ترتيب حسب رقم الباص
            .Select(b => new BusDto(        // تحويل الكيان إلى DTO
                b.BusId,
                b.Model,
                b.PlateNumber,
                b.Capacity,
                b.Status))
            .ToListAsync(ct);               // تنفيذ الاستعلام على الداتا بيس
    }
}
