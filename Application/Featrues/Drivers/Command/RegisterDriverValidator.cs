using Application.Featrues.Users.Common;
using Application.IRepo;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.Drivers.Command;

// التحقق من بيانات تسجيل السائق: قواعد المستخدم المشتركة (من الأب) + قواعد السائق
public class RegisterDriverValidator : UserRegistrationValidator<RegisterDriverCommand>
{
    public RegisterDriverValidator(IAppDbContext context) : base(context)
    {
        // نوع السائق مطلوب وبحد أقصى 50 حرف (مطابق للداتا بيس)
        RuleFor(x => x.DriverType)
            .NotEmpty().WithMessage("DriverType is required.")
            .MaximumLength(50);

        // رقم الرخصة مطلوب، بحد أقصى 50 حرف، وغير مكرر
        RuleFor(x => x.LicenseNumber)
            .NotEmpty().WithMessage("LicenseNumber is required.")
            .MaximumLength(50)
            .MustAsync(async (license, ct) =>
                !await context.Drivers.AnyAsync(d => d.LicenseNumber == license.Trim(), ct))
            .WithMessage("This license number is already registered.");

        // تاريخ انتهاء الرخصة لازم يكون في المستقبل
        RuleFor(x => x.LicenseExpiry)
            .GreaterThan(DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("LicenseExpiry must be in the future.");

        // رقم الشارة مطلوب، بحد أقصى 50 حرف، وغير مكرر
        RuleFor(x => x.BadgeNumber)
            .NotEmpty().WithMessage("BadgeNumber is required.")
            .MaximumLength(50)
            .MustAsync(async (badge, ct) =>
                !await context.Drivers.AnyAsync(d => d.BadgeNumber == badge.Trim(), ct))
            .WithMessage("This badge number is already registered.");

        // حالة الدوام مطلوبة وبحد أقصى 30 حرف
        RuleFor(x => x.ShiftStatus)
            .NotEmpty()
            .MaximumLength(30);
    }
}
