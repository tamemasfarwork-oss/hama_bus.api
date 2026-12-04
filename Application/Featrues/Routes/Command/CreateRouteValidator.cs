using Application.IRepo;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.Routes.Command;

// التحقق من صحة بيانات إضافة خط قبل تنفيذها
public class CreateRouteValidator : AbstractValidator<CreateRouteCommand>
{
    public CreateRouteValidator(IAppDbContext context)
    {
        // كود الخط مطلوب (حد أقصى 30) وغير مكرر
        RuleFor(x => x.RouteCode)
            .NotEmpty().WithMessage("RouteCode is required.")
            .MaximumLength(30)
            .MustAsync(async (code, ct) =>
                !await context.Routes.AnyAsync(r => r.RouteCode == code.Trim(), ct))
            .WithMessage("A route with this code already exists.");

        // اسم الخط مطلوب وبحد أقصى 150 حرف
        RuleFor(x => x.RouteName)
            .NotEmpty().WithMessage("RouteName is required.")
            .MaximumLength(150);

        // نقطة البداية مطلوبة وبحد أقصى 150 حرف
        RuleFor(x => x.StartPoint)
            .NotEmpty().WithMessage("StartPoint is required.")
            .MaximumLength(150);

        // نقطة النهاية مطلوبة للخط TwoWay فقط (الدائري ينتهي حيث بدأ)، وبحد أقصى 150 حرف
        RuleFor(x => x.EndPoint)
            .NotEmpty().When(x => x.Direction != "Circular")
            .WithMessage("EndPoint is required for TwoWay routes.")
            .MaximumLength(150);

        // المدة التقديرية لازم تكون أكبر من صفر
        RuleFor(x => x.EstimatedDuration)
            .GreaterThan(0).WithMessage("EstimatedDuration must be greater than 0.");

        // نوع الخط يحدده الأدمن: Circular (دائري) أو TwoWay (ذهاب وإياب)
        RuleFor(x => x.Direction)
            .NotEmpty().WithMessage("Direction is required.")
            .Must(d => AllowedDirections.Contains(d))
            .WithMessage("Direction must be one of: Circular, TwoWay.");
    }

    // أنواع الخطوط المسموحة
    private static readonly string[] AllowedDirections = ["Circular", "TwoWay"];
}
