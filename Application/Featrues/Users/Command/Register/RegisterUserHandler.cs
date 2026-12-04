using Application.IRepo;
using Application.IServices;
using Domin.Entities;
using MediatR;

namespace Application.Featrues.Users.Command.Register;

// ينفذ طلب التسجيل ويحفظ المستخدم الجديد في الداتا بيس
public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, int>
{
    // الاتصال بالداتا بيس عبر الواجهة
    private readonly IAppDbContext _context;

    // خدمة تشفير كلمات المرور
    private readonly IPasswordHasher _hasher;

    public RegisterUserHandler(IAppDbContext context, IPasswordHasher hasher)
    {
        _context = context;
        _hasher = hasher;
    }

    public async Task<int> Handle(RegisterUserCommand command, CancellationToken ct)
    {
        // بناء كائن المستخدم من بيانات الطلب (مع إزالة الفراغات الزائدة)
        var user = new User
        {
            FullName = command.FullName.Trim(),
            DateOfBirth = command.DateOfBirth,
            Gmail = command.Gmail.Trim(),
            Username = command.Username.Trim(),
            PhoneNumber = command.PhoneNumber.Trim(),
            PasswordHash = _hasher.Hash(command.Password), // لا نخزن كلمة المرور الأصلية أبداً
            Role = command.Role                             // الدور الذي حدده الأدمن
        };

        // إضافة المستخدم وحفظه في الداتا بيس
        _context.Users.Add(user);
        await _context.SaveChangesAsync(ct);

        // إرجاع رقم المستخدم الذي تم توليده
        return user.UserId;
    }
}
