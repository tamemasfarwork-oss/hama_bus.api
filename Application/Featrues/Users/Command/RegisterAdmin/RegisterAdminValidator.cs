using Application.Featrues.Users.Common;
using Application.IRepo;

namespace Application.Featrues.Users.Command.RegisterAdmin;

// التحقق من بيانات إنشاء الأدمن (كل القواعد مشتركة من الأب)
public class RegisterAdminValidator : UserRegistrationValidator<RegisterAdminCommand>
{
    public RegisterAdminValidator(IAppDbContext context) : base(context)
    {
    }
}
