using Application.IRepo;
using Domin.Entities;
using MediatR;

namespace Application.Featrues.RouteStops.Command;

// ينفذ طلب ربط محطة بخط ويحفظه في الداتا بيس
public class CreateRouteStopHandler : IRequestHandler<CreateRouteStopCommand, int>
{
    // الاتصال بالداتا بيس عبر الواجهة (Dependency Injection)
    private readonly IAppDbContext _context;

    public CreateRouteStopHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateRouteStopCommand command, CancellationToken ct)
    {
        // بناء كائن الربط من بيانات الطلب (الترتيب كما حدده المستخدم)
        var routeStop = new RouteStop
        {
            RouteId = command.RouteId,
            StopId = command.StopId,
            StopOrder = command.StopOrder
        };

        // إضافة الربط وحفظه في الداتا بيس
        _context.RouteStops.Add(routeStop);
        await _context.SaveChangesAsync(ct);

        // إرجاع رقم السجل الذي تم توليده
        return routeStop.RouteStopsId;
    }
}
