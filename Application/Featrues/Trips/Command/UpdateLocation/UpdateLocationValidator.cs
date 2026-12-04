using Application.IRepo;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.Trips.Command.UpdateLocation;

// التحقق من صحة طلب تحديث الموقع قبل تنفيذه
public class UpdateLocationValidator : AbstractValidator<UpdateLocationCommand>
{
    public UpdateLocationValidator(IAppDbContext context)
    {
        // الرحلة لازم تكون موجودة وجارية (لا نقبل مواقع لرحلة منتهية)
        RuleFor(x => x.TripId)
            .GreaterThan(0)
            .MustAsync(async (id, ct) => await context.Trips.AnyAsync(t => t.TripId == id, ct))
            .WithMessage("Trip not found.")
            .MustAsync(async (id, ct) => await context.Trips.AnyAsync(t => t.TripId == id && t.Status == "InProgress", ct))
            .WithMessage("This trip is not in progress.");

        // خط العرض بين -90 و 90
        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90m, 90m)
            .WithMessage("Latitude must be between -90 and 90.");

        // خط الطول بين -180 و 180
        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180m, 180m)
            .WithMessage("Longitude must be between -180 and 180.");

        // السرعة (إذا أُرسلت) لا تكون سالبة
        RuleFor(x => x.Speed)
            .GreaterThanOrEqualTo(0)
            .When(x => x.Speed != null)
            .WithMessage("Speed cannot be negative.");

        // وقت القراءة (إذا أُرسل) لا يكون في المستقبل (نسمح بدقيقة فرق ساعة الجهاز)
        RuleFor(x => x.RecordedAt)
            .Must(t => t!.Value.ToUniversalTime() <= DateTime.UtcNow.AddMinutes(1))
            .When(x => x.RecordedAt != null)
            .WithMessage("RecordedAt cannot be in the future.");
    }
}
