using Application.IRepo;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.RouteStops.Query;

// التحقق من أن الخط المطلوب موجود قبل جلب محطاته
public class GetRouteStopsValidator : AbstractValidator<GetRouteStopsQuery>
{
    public GetRouteStopsValidator(IAppDbContext context)
    {
        // الخط لازم يكون موجود في الداتا بيس
        RuleFor(x => x.RouteId)
            .GreaterThan(0)
            .MustAsync(async (id, ct) => await context.Routes.AnyAsync(r => r.RouteId == id, ct))
            .WithMessage("Route not found.");
    }
}
