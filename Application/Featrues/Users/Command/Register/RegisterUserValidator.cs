using Application.IRepo;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.Users.Command.Register;

// التحقق من صحة بيانات التسجيل قبل تنفيذها
public class RegisterUserValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserValidator(IAppDbContext context)
    {
        // الاسم الكامل مطلوب وبحد أقصى 150 حرف
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("FullName is required.")
            .MaximumLength(150);

        // تاريخ الميلاد لازم يكون في الماضي
        RuleFor(x => x.DateOfBirth)
            .LessThan(DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("DateOfBirth must be in the past.");

        // الإيميل مطلوب وصحيح وغير مكرر
        RuleFor(x => x.Gmail)
            .NotEmpty().WithMessage("Gmail is required.")
            .EmailAddress()
            .MaximumLength(150)
            .MustAsync(async (gmail, ct) =>
                !await context.Users.AnyAsync(u => u.Gmail == gmail.Trim(), ct))
            .WithMessage("This email is already registered.");

        // اسم المستخدم مطلوب وغير مكرر
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username is required.")
            .MaximumLength(100)
            .MustAsync(async (username, ct) =>
                !await context.Users.AnyAsync(u => u.Username == username.Trim(), ct))
            .WithMessage("This username is already taken.");

        // رقم الهاتف مطلوب وغير مكرر
        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("PhoneNumber is required.")
            .MaximumLength(20)
            .MustAsync(async (phone, ct) =>
                !await context.Users.AnyAsync(u => u.PhoneNumber == phone.Trim(), ct))
            .WithMessage("This phone number is already registered.");

        // كلمة المرور مطلوبة بحد أدنى 6 أحرف
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(6);

        // الدور لازم يكون واحد من الأدوار المسموحة
        RuleFor(x => x.Role)
            .Must(r => AllowedRoles.Contains(r))
            .WithMessage("Role must be one of: Citizen, Driver, Admin.");
    }

    // الأدوار المسموحة في النظام
    private static readonly string[] AllowedRoles = ["Citizen", "Driver", "Admin"];
}
