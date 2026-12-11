using Application.Featrues.Users.Common;
using Application.IRepo;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.Users.Command.Register;

// التحقق من بيانات تسجيل المواطن: قواعد المستخدم المشتركة (من الأب) + قواعد المواطن
public class RegisterUserValidator : UserRegistrationValidator<RegisterUserCommand>
{
    public RegisterUserValidator(IAppDbContext context) : base(context)
    {
        // الرقم الوطني مطلوب، بحد أقصى 50 حرف، وغير مكرر
        RuleFor(x => x.NoId)
            .NotEmpty().WithMessage("NoId is required.")
            .MaximumLength(50)
            .MustAsync(async (noId, ct) =>
                !await context.Citizens.AnyAsync(c => c.NoId == noId.Trim(), ct))
            .WithMessage("This national ID is already registered.");

        // نوع الراكب مطلوب وبحد أقصى 30 حرف
        RuleFor(x => x.PassengerType)
            .NotEmpty().WithMessage("PassengerType is required.")
            .MaximumLength(30);

        // رابط الوثيقة اختياري وبحد أقصى 500 حرف
        RuleFor(x => x.DocumentUrl)
            .MaximumLength(500);
    }
}
