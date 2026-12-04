using Application.IRepo;
using Domin.Entities;
using MediatR;

namespace Application.Featrues.Routes.Command;

// ينفذ طلب إضافة خط ويحفظه في الداتا بيس
public class CreateRouteHandler : IRequestHandler<CreateRouteCommand, int>
{
    // الاتصال بالداتا بيس عبر الواجهة (Dependency Injection)
    private readonly IAppDbContext _context;

    public CreateRouteHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateRouteCommand command, CancellationToken ct)
    {
        // بناء كائن الخط من بيانات الطلب (مع إزالة الفراغات الزائدة)
        var route = new Route
        {
            RouteCode = command.RouteCode.Trim(),
            RouteName = command.RouteName.Trim(),
            StartPoint = command.StartPoint.Trim(),
            // الخط الدائري ينتهي حيث بدأ: إذا لم تُرسل نقطة النهاية نستخدم نقطة البداية
            EndPoint = string.IsNullOrWhiteSpace(command.EndPoint)
                ? command.StartPoint.Trim()
                : command.EndPoint.Trim(),
            EstimatedDuration = command.EstimatedDuration,
            Direction = command.Direction.Trim(),
            IsActive = command.IsActive
        };

        // إضافة الخط للـ Context وحفظه في الداتا بيس
        _context.Routes.Add(route);
        await _context.SaveChangesAsync(ct);

        // إرجاع رقم الخط الذي تم توليده
        return route.RouteId;
    }
}
