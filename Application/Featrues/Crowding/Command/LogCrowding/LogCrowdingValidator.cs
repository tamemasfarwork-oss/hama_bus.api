using Application.IRepo;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.Crowding.Command.LogCrowding;

// التحقق من صحة طلب تسجيل الزحمة قبل تنفيذه
public class LogCrowdingValidator : AbstractValidator<LogCrowdingCommand>
{
    // هامش بسيط لفرق ساعة الجهاز عن ساعة السيرفر
    private static readonly TimeSpan ClockTolerance = TimeSpan.FromMinutes(1);

    public LogCrowdingValidator(IAppDbContext context)
    {
        // المعرّف الذي يولّده التطبيق مطلوب (Guid.Empty غير مقبول)
        RuleFor(x => x.ClientId)
            .NotEmpty()
            .WithMessage("ClientId is required.");

        // الرحلة لازم تكون موجودة (نقبل رحلة منتهية لأن السجل قد يصل متأخراً من الأوفلاين)
        RuleFor(x => x.TripId)
            .GreaterThan(0)
            .MustAsync(async (id, ct) => await context.Trips.AnyAsync(t => t.TripId == id, ct))
            .WithMessage("Trip not found.");

        // مستوى الزحمة لازم يكون موجوداً في جدول CROWDING_LEVELS
        RuleFor(x => x.Crowding)
            .MustAsync(async (level, ct) => await context.CrowdingLevels.AnyAsync(l => l.LevelId == level, ct))
            .WithMessage("Crowding level not found.");

        // المحطة (إذا أُرسلت) لازم تكون موجودة
        RuleFor(x => x.StopId)
            .MustAsync(async (id, ct) => await context.Stops.AnyAsync(s => s.StopId == id, ct))
            .When(x => x.StopId != null)
            .WithMessage("Stop not found.");

        // وقت التسجيل (إذا أُرسل) لا يكون في المستقبل
        RuleFor(x => x.RecordedAt)
            .Must(t => t!.Value.ToUniversalTime() <= DateTime.UtcNow + ClockTolerance)
            .When(x => x.RecordedAt != null)
            .WithMessage("RecordedAt cannot be in the future.");

        // وقت التسجيل لازم يقع ضمن زمن الرحلة (من بدايتها إلى نهايتها، أو الآن إذا ما زالت جارية)
        // هذا يسمح بقبول تسجيلات الأوفلاين المتأخرة ويرفض الأوقات غير المنطقية
        RuleFor(x => x)
            .MustAsync(async (x, ct) =>
            {
                var trip = await context.Trips.AsNoTracking()
                    .Where(t => t.TripId == x.TripId)
                    .Select(t => new { t.StartTime, t.EndTime })
                    .FirstOrDefaultAsync(ct);

                // الرحلة غير موجودة: القاعدة الخاصة بالرحلة هي التي تُبلّغ
                if (trip == null) return true;

                var at = x.RecordedAt!.Value.ToUniversalTime();
                var end = trip.EndTime ?? DateTime.UtcNow;
                return at >= trip.StartTime - ClockTolerance && at <= end + ClockTolerance;
            })
            .When(x => x.RecordedAt != null)
            .WithName("RecordedAt")
            .WithMessage("RecordedAt must fall within the trip's time range.");
    }
}
