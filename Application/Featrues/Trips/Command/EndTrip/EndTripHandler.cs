using Application.IRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.Trips.Command.EndTrip;

// ينفذ طلب إنهاء الرحلة: يغيّر حالتها إلى Completed ويسجل وقت الانتهاء
public class EndTripHandler : IRequestHandler<EndTripCommand, EndTripResult>
{
    // الاتصال بالداتا بيس عبر الواجهة (Dependency Injection)
    private readonly IAppDbContext _context;

    public EndTripHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<EndTripResult> Handle(EndTripCommand command, CancellationToken ct)
    {
        // جلب الرحلة (بدون AsNoTracking لأننا سنعدّلها)
        var trip = await _context.Trips.FirstAsync(t => t.TripId == command.TripId, ct);

        // تغيير الحالة وتسجيل وقت الانتهاء (بتوقيت UTC)
        trip.Status = "Completed";
        trip.EndTime = DateTime.UtcNow;

        // حفظ التعديل في الداتا بيس
        await _context.SaveChangesAsync(ct);

        // المدة الفعلية للرحلة بالدقائق
        var duration = (int)Math.Round((trip.EndTime.Value - trip.StartTime).TotalMinutes);

        // إرجاع نتيجة الإنهاء
        return new EndTripResult(trip.TripId, trip.Status, trip.EndTime.Value, duration);
    }
}
