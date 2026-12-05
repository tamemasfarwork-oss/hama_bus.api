using Application.IRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.Buses.Query.CountBuses;

// ينفذ عدّ الباصات في الداتا بيس
public class CountBusesHandler : IRequestHandler<CountBusesQuery, CountBusesDto>
{
    // الاتصال بالداتا بيس عبر الواجهة
    private readonly IAppDbContext _context;

    public CountBusesHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<CountBusesDto> Handle(CountBusesQuery query, CancellationToken ct)
    {
        // COUNT(*) مباشرة بالداتا بيس، بدون ما نجيب الباصات للذاكرة
        var total = await _context.Buses
            .AsNoTracking()
            .CountAsync(ct);

        return new CountBusesDto(total);
    }
}
