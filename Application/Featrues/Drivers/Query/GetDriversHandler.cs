using Application.IRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.Drivers.Query;

// ينفذ طلب جلب السائقين من الداتا بيس
public class GetDriversHandler : IRequestHandler<GetDriversQuery, List<DriverDto>>
{
    // الاتصال بالداتا بيس عبر الواجهة
    private readonly IAppDbContext _context;

    public GetDriversHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<DriverDto>> Handle(GetDriversQuery query, CancellationToken ct)
    {
        return await _context.Drivers
            .AsNoTracking()                 // قراءة فقط، بدون تتبع التغييرات
            .OrderBy(d => d.DriverId)       // ترتيب حسب رقم السائق
            .Select(d => new DriverDto(     // تحويل الكيان إلى DTO
                d.DriverId,
                d.UserId,
                d.User.FullName,
                d.User.PhoneNumber,
                d.DriverType,
                d.LicenseNumber,
                d.LicenseExpiry,
                d.BadgeNumber,
                d.ShiftStatus))
            .ToListAsync(ct);
    }
}
