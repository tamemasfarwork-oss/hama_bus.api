using Application.IRepo;
using Domin.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.Trips.Command.UpdateLocation;

// ينفذ طلب تحديث الموقع: يحفظ موقع الباص الحالي في جدول BUS_LOCATIONS
public class UpdateLocationHandler : IRequestHandler<UpdateLocationCommand>
{
    // الاتصال بالداتا بيس عبر الواجهة (Dependency Injection)
    private readonly IAppDbContext _context;

    public UpdateLocationHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdateLocationCommand command, CancellationToken ct)
    {
        // رقم الباص نأخذه من الرحلة (وليس من السائق) حتى لا يمكن ربط موقع بباص غير باص الرحلة
        var busId = await _context.Trips
            .AsNoTracking()
            .Where(t => t.TripId == command.TripId)
            .Select(t => t.BusId)
            .FirstAsync(ct);

        // بناء سجل الموقع (وقت القراءة بـ UTC، وإن لم يُرسل نستخدم الوقت الحالي)
        var location = new BusLocation
        {
            TripId = command.TripId,
            BusId = busId,
            Latitude = command.Latitude,
            Longitude = command.Longitude,
            Speed = command.Speed,
            RecordedAt = command.RecordedAt?.ToUniversalTime() ?? DateTime.UtcNow
        };

        // إضافة الموقع وحفظه في الداتا بيس
        _context.BusLocations.Add(location);
        await _context.SaveChangesAsync(ct);
    }
}
