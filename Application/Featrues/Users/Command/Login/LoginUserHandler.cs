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
        // نجلب المستخدم مع رقم ملف المواطن/السائق (إن وجد) في استعلام واحد
        var user = await _context.Users
            .AsNoTracking()
            .Where(u => u.Username == command.Username.Trim())
            .Select(u => new
            {
                u.UserId,
                u.FullName,
                u.Username,
                u.Role,
                u.PasswordHash,
                CitizenId = (int?)u.Citizen!.CitizenId,
                DriverId = (int?)u.Driver!.DriverId
            })
            .FirstOrDefaultAsync(ct);

        // رسالة واحدة للحالتين (مستخدم غير موجود / كلمة مرور خاطئة) حتى لا نكشف أي منهما
        if (user is null || !_hasher.Verify(command.Password, user.PasswordHash))
            throw new InvalidCredentialsException();

        // نجاح الدخول: نرجع بيانات المستخدم مع الدور ورقم المواطن أو السائق
        return new LoginUserResult(user.UserId, user.FullName, user.Username, user.Role, user.CitizenId, user.DriverId);
    }
}
