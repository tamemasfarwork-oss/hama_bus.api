using FluentValidation;

namespace Application.Featrues.Users.Command.Login;

// التحقق من أن حقول تسجيل الدخول غير فارغة
public class LoginUserValidator : AbstractValidator<LoginUserCommand>
{
    public LoginUserValidator()
    {
        // اسم المستخدم مطلوب
        RuleFor(x => x.Username).NotEmpty().WithMessage("Username is required.");

        // كلمة المرور مطلوبة
        RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required.");
    }
}
