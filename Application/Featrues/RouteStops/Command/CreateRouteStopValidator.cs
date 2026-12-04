using Application.IRepo;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.RouteStops.Command;

// التحقق من صحة بيانات ربط محطة بخط قبل تنفيذها
public class CreateRouteStopValidator : AbstractValidator<CreateRouteStopCommand>
{
    public CreateRouteStopValidator(IAppDbContext context)
    {
        // الخط لازم يكون موجود في الداتا بيس
        RuleFor(x => x.RouteId)
            .GreaterThan(0)
            .MustAsync(async (id, ct) => await context.Routes.AnyAsync(r => r.RouteId == id, ct))
            .WithMessage("Route not found.");

        // المحطة لازم تكون موجودة في الداتا بيس
        RuleFor(x => x.StopId)
            .GreaterThan(0)
            .MustAsync(async (id, ct) => await context.Stops.AnyAsync(s => s.StopId == id, ct))
            .WithMessage("Stop not found.");

        // الترتيب يبدأ من 1
        RuleFor(x => x.StopOrder)
            .GreaterThan(0).WithMessage("StopOrder must be greater than 0.");

        // منع استخدام ترتيب موجود مسبقاً في نفس الخط (يتعارض مع القيد الفريد في الداتا بيس)
        RuleFor(x => x)
            .MustAsync(async (x, ct) =>
                !await context.RouteStops.AnyAsync(rs => rs.RouteId == x.RouteId && rs.StopOrder == x.StopOrder, ct))
            .WithName("StopOrder")
            .WithMessage("This StopOrder is already used in this route.");

        // ملاحظة: يُسمح بتكرار نفس المحطة في نفس الخط (مثل عين اللوزة في الخط الدائري)، بشرط اختلاف الترتيب
    }
}
