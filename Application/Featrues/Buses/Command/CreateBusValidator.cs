using Application.IRepo;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.Buses.Command;

// التحقق من صحة بيانات إضافة باص قبل تنفيذها
public class CreateBusValidator : AbstractValidator<CreateBusCommand>
{
    public CreateBusValidator(IAppDbContext context)
    {
        // الموديل مطلوب وبحد أقصى 100 حرف (مطابق للداتا بيس)
        RuleFor(x => x.Model)
            .NotEmpty().WithMessage("Model is required.")
            .MaximumLength(100);

        // رقم اللوحة مطلوب، بحد أقصى 30 حرف، وغير مكرر
        RuleFor(x => x.PlateNumber)
            .NotEmpty().WithMessage("PlateNumber is required.")
            .MaximumLength(30)
            .MustAsync(async (plate, ct) =>
                !await context.Buses.AnyAsync(b => b.PlateNumber == plate.Trim(), ct))
            .WithMessage("A bus with this plate number already exists.");

        // السعة لازم تكون أكبر من صفر
        RuleFor(x => x.Capacity)
            .GreaterThan(0).WithMessage("Capacity must be greater than 0.");

        // الحالة مطلوبة وبحد أقصى 30 حرف
        RuleFor(x => x.Status)
            .NotEmpty()
            .MaximumLength(30);
    }
}
