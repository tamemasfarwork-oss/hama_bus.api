using Application.IRepo;
using Domin.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.Crowding.Command.LogCrowding;

// ينفذ طلب تسجيل الزحمة: يحفظ تقدير السائق في TRIP_CROWDING_LOGS (بدون تكرار)
public class LogCrowdingHandler : IRequestHandler<LogCrowdingCommand, LogCrowdingResult>
{
    // مصدر التقدير: السائق (لاحقاً يمكن إضافة مصادر أخرى مثل Auto المحسوب من عدد الصاعدين)
    private const string DriverSource = "Driver";

    // الاتصال بالداتا بيس عبر الواجهة (Dependency Injection)
    private readonly IAppDbContext _context;

    public LogCrowdingHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<LogCrowdingResult> Handle(LogCrowdingCommand command, CancellationToken ct)
    {
        // إذا وصل نفس الـ ClientId سابقاً (إعادة إرسال) نرجع السجل الموجود ونعتبره نجاحاً
        var existing = await _context.TripCrowdingLogs
            .AsNoTracking()
            .Where(l => l.ClientId == command.ClientId)
            .Select(l => (int?)l.LogId)
            .FirstOrDefaultAsync(ct);

        if (existing != null)
            return new LogCrowdingResult(existing.Value, AlreadyRecorded: true);

        var now = DateTime.UtcNow;

        // بناء السجل: وقت التسجيل من جهاز السائق، ووقت المزامنة هو وقت وصول الطلب
        var log = new TripCrowdingLog
        {
            ClientId = command.ClientId,
            TripId = command.TripId,
            Crowding = command.Crowding,
            StopId = command.StopId,
            Source = DriverSource,
            RecordedAt = command.RecordedAt?.ToUniversalTime() ?? now,
            IsSynced = true,
            SyncedAt = now
        };

        _context.TripCrowdingLogs.Add(log);

        try
        {
            await _context.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // طلبان بنفس الـ ClientId وصلا بنفس اللحظة: الـ Unique Index رفض الثاني
            // نرجع السجل الذي سبقه بدل إظهار خطأ للتطبيق
            var winner = await _context.TripCrowdingLogs
                .AsNoTracking()
                .Where(l => l.ClientId == command.ClientId)
                .Select(l => (int?)l.LogId)
                .FirstOrDefaultAsync(ct);

            if (winner == null) throw;
            return new LogCrowdingResult(winner.Value, AlreadyRecorded: true);
        }

        return new LogCrowdingResult(log.LogId, AlreadyRecorded: false);
    }
}
