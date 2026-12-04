using Application.IRepo;
using Domin.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.Trips.Command.StartTrip;

// ينفذ طلب بدء الرحلة: يحدد الاتجاه ويفتح رحلة جديدة بحالة InProgress
public class StartTripHandler : IRequestHandler<StartTripCommand, StartTripResult>
{
    // سوريا بتوقيت UTC+3 ثابت (نستخدمه لتاريخ الرحلة والشفت فقط)
    private static readonly TimeSpan LocalOffset = TimeSpan.FromHours(3);

    // الاتصال بالداتا بيس عبر الواجهة (Dependency Injection)
    private readonly IAppDbContext _context;

    public StartTripHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<StartTripResult> Handle(StartTripCommand command, CancellationToken ct)
    {
        // جلب الخط لمعرفة نوعه (Circular / TwoWay)
        var route = await _context.Routes
            .AsNoTracking()
            .FirstAsync(r => r.RouteId == command.RouteId, ct);

        // الوقت الحالي: UTC للتخزين، والمحلي لحساب التاريخ والشفت
        var now = DateTime.UtcNow;
        var localNow = now + LocalOffset;
        var today = DateOnly.FromDateTime(localNow);

        // تحديد اتجاه الرحلة
        string? direction = null;
        if (route.Direction == "TwoWay")
        {
            if (command.Direction != null)
            {
                // السائق حدد الاتجاه بنفسه
                direction = command.Direction;
            }
            else
            {
                // آخر رحلة مكتملة لنفس الباص على نفس الخط، وفي نفس اليوم فقط
                // (رحلة الأمس لا علاقة لها برحلة اليوم الأولى)
                var lastDirection = await _context.Trips
                    .AsNoTracking()
                    .Where(t => t.BusId == command.BusId
                             && t.RouteId == command.RouteId
                             && t.Status == "Completed"
                             && t.TripDate == today)
                    .OrderByDescending(t => t.StartTime)
                    .Select(t => t.Direction)
                    .FirstOrDefaultAsync(ct);

                // نقلب الاتجاه عن آخر رحلة، وإذا ما في رحلة سابقة نبدأ بـ Forward
                direction = lastDirection == "Forward" ? "Return" : "Forward";
            }
        }
        // الخط الدائري: الاتجاه يبقى فارغاً

        // بناء الرحلة الجديدة
        var trip = new Trip
        {
            DriverId = command.DriverId,
            BusId = command.BusId,
            RouteId = command.RouteId,
            Direction = direction,
            Status = "InProgress",                             // الرحلة جارية
            StartTime = now,                                   // وقت الضغط على الزر
            TripDate = today,                                  // تاريخ اليوم المحلي
            Shift = localNow.Hour < 12 ? "Morning" : "Evening" // الشفت حسب الساعة المحلية
        };

        // إضافة الرحلة وحفظها في الداتا بيس
        _context.Trips.Add(trip);
        await _context.SaveChangesAsync(ct);

        // إرجاع رقم الرحلة واتجاهها ووقت البدء
        return new StartTripResult(trip.TripId, trip.Direction, trip.StartTime);
    }
}
