using Application.Featrues.Users.Common;
using Application.IRepo;
using Application.IServices;
using Domin.Entities;
using MediatR;

namespace Application.Featrues.Users.Command.Register;

// ينفذ طلب تسجيل المواطن ويحفظه في الداتا بيس
public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, RegisterUserResult>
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

    public async Task<RegisterUserResult> Handle(RegisterUserCommand command, CancellationToken ct)
    {
        // الدور دائماً Citizen في التسجيل العام
        var user = UserFactory.Create(command, _hasher, Roles.Citizen);

        // ربط بيانات المواطن بالمستخدم (تُحفظ معه في عملية واحدة)، وحالة التحقق دائماً Pending
        user.Citizen = new Citizen
        {
            NoId = command.NoId.Trim(),
            PassengerType = command.PassengerType.Trim(),
            DocumentUrl = command.DocumentUrl?.Trim(),
            VerificationStatus = "Pending"
        };

        // إضافة المستخدم وحفظه في الداتا بيس
        _context.Users.Add(user);
        await _context.SaveChangesAsync(ct);

        // إرجاع رقم المستخدم ورقم المواطن اللذين تم توليدهما
        return new RegisterUserResult(user.UserId, user.Citizen.CitizenId);
    }
}
