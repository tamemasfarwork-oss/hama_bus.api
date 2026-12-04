using Application.IRepo;
using Domin.Entities;
using MediatR;

namespace Application.Featrues.Stops.Command;

// ينفذ طلب إضافة محطة ويحفظها في الداتا بيس
public class CreateStopHandler : IRequestHandler<CreateStopCommand, int>
{
    // الاتصال بالداتا بيس عبر الواجهة (Dependency Injection)
    private readonly IAppDbContext _context;

    public CreateStopHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateStopCommand command, CancellationToken ct)
    {
        // بناء كائن المحطة من بيانات الطلب (مع إزالة الفراغات الزائدة)
        var stop = new Stop
        {
            StopName = command.StopName.Trim(),
            Latitude = command.Latitude,
            Longitude = command.Longitude,
            Aliases = command.Aliases?.Trim()
        };

        // إضافة المحطة للـ Context وحفظها في الداتا بيس
        _context.Stops.Add(stop);
        await _context.SaveChangesAsync(ct);

        // إرجاع رقم المحطة الذي تم توليده
        return stop.StopId;
    }
}
