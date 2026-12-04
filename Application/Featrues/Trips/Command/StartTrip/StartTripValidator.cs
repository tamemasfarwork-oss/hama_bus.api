using Application.IRepo;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.Trips.Command.StartTrip;

// التحقق من صحة بيانات بدء الرحلة قبل تنفيذها
public class StartTripValidator : AbstractValidator<StartTripCommand>
{
    public StartTripValidator(IAppDbContext context)
    {
        // السائق لازم يكون موجود، وما يكون عنده رحلة جارية
        RuleFor(x => x.DriverId)
            .GreaterThan(0)
            .MustAsync(async (id, ct) => await context.Drivers.AnyAsync(d => d.DriverId == id, ct))
            .WithMessage("Driver not found.")
            .MustAsync(async (id, ct) => !await context.Trips.AnyAsync(t => t.DriverId == id && t.Status == "InProgress", ct))
            .WithMessage("This driver already has a trip in progress.");

        // الباص لازم يكون موجود وحالته Active، وما يكون عليه رحلة جارية
        RuleFor(x => x.BusId)
            .GreaterThan(0)
            .MustAsync(async (id, ct) => await context.Buses.AnyAsync(b => b.BusId == id, ct))
            .WithMessage("Bus not found.")
            .MustAsync(async (id, ct) => await context.Buses.AnyAsync(b => b.BusId == id && b.Status == "Active", ct))
            .WithMessage("This bus is not active.")
            .MustAsync(async (id, ct) => !await context.Trips.AnyAsync(t => t.BusId == id && t.Status == "InProgress", ct))
            .WithMessage("This bus already has a trip in progress.");

        // الخط لازم يكون موجود وفعّال
        RuleFor(x => x.RouteId)
            .GreaterThan(0)
            .MustAsync(async (id, ct) => await context.Routes.AnyAsync(r => r.RouteId == id, ct))
            .WithMessage("Route not found.")
            .MustAsync(async (id, ct) => await context.Routes.AnyAsync(r => r.RouteId == id && r.IsActive, ct))
            .WithMessage("This route is not active.");

        // الاتجاه (إذا أُرسل) لازم يكون Forward أو Return
        RuleFor(x => x.Direction)
            .Must(d => d is "Forward" or "Return")
            .When(x => x.Direction != null)
            .WithMessage("Direction must be one of: Forward, Return.");

        // الاتجاه لا يُرسل إلا للخط TwoWay (الدائري ليس له اتجاه)
        RuleFor(x => x)
            .MustAsync(async (x, ct) =>
                await context.Routes.AnyAsync(r => r.RouteId == x.RouteId && r.Direction == "TwoWay", ct))
            .When(x => x.Direction != null)
            .WithName("Direction")
            .WithMessage("Direction can only be set for TwoWay routes.");
    }
}
