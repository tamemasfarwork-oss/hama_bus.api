using Application.Exceptions;
using Application.IRepo;
using Application.IServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.Users.Command.Login;

// ينفذ طلب تسجيل الدخول: يتحقق من المستخدم وكلمة المرور
public class LoginUserHandler : IRequestHandler<LoginUserCommand, LoginUserResult>
{
    // الاتصال بالداتا بيس عبر الواجهة
    private readonly IAppDbContext _context;

    // خدمة تشفير كلمات المرور
    private readonly IPasswordHasher _hasher;

    public LoginUserHandler(IAppDbContext context, IPasswordHasher hasher)
    {
        _context = context;
        _hasher = hasher;
    }

    public async Task<LoginUserResult> Handle(LoginUserCommand command, CancellationToken ct)
    {
        // البحث عن المستخدم باسم المستخدم
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == command.Username.Trim(), ct);

        // رسالة واحدة للحالتين (مستخدم غير موجود / كلمة مرور خاطئة) حتى لا نكشف أي منهما
        if (user is null || !_hasher.Verify(command.Password, user.PasswordHash))
            throw new InvalidCredentialsException();

        // نجاح الدخول: نرجع بيانات المستخدم الأساسية
        return new LoginUserResult(user.UserId, user.FullName, user.Username, user.Role);
    }
}
