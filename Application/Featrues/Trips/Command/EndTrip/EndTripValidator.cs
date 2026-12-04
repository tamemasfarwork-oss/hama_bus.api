using Application.IRepo;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.Trips.Command.EndTrip;

// التحقق من صحة طلب إنهاء الرحلة قبل تنفيذه
public class EndTripValidator : AbstractValidator<EndTripCommand>
{
    public EndTripValidator(IAppDbContext context)
    {
        // الرحلة لازم تكون موجودة، وحالتها InProgress (لا ننهي رحلة منتهية أو غير مبدوءة)
        RuleFor(x => x.TripId)
            .GreaterThan(0)
            .MustAsync(async (id, ct) => await context.Trips.AnyAsync(t => t.TripId == id, ct))
            .WithMessage("Trip not found.")
            .MustAsync(async (id, ct) => await context.Trips.AnyAsync(t => t.TripId == id && t.Status == "InProgress", ct))
            .WithMessage("This trip is not in progress.");
    }
}
