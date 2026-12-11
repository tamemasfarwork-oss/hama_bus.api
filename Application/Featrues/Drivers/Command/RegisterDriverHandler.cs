using Application.Featrues.Users.Common;
using Application.IRepo;
using Application.IServices;
using Domin.Entities;
using MediatR;

namespace Application.Featrues.Drivers.Command;

// ينفذ طلب تسجيل سائق: ينشئ المستخدم وسجل السائق ويحفظهما في SaveChanges واحد (إما ينجحان معاً أو يفشلان معاً)
public class RegisterDriverHandler : IRequestHandler<RegisterDriverCommand, RegisterDriverResult>
{
    private readonly IAppDbContext _context;
    private readonly IPasswordHasher _hasher;

    public RegisterDriverHandler(IAppDbContext context, IPasswordHasher hasher)
    {
        _context = context;
        _hasher = hasher;
    }

    public async Task<RegisterDriverResult> Handle(RegisterDriverCommand command, CancellationToken ct)
    {
        // الدور دائماً Driver
        var user = UserFactory.Create(command, _hasher, Roles.Driver);

        // ربط بيانات السائق بالمستخدم (EF يحفظ الاثنين في transaction واحدة)
        user.Driver = new Driver
        {
            DriverType = command.DriverType.Trim(),
            LicenseNumber = command.LicenseNumber.Trim(),
            LicenseExpiry = command.LicenseExpiry,
            BadgeNumber = command.BadgeNumber.Trim(),
            ShiftStatus = command.ShiftStatus.Trim()
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(ct);

        return new RegisterDriverResult(user.UserId, user.Driver.DriverId);
    }
}
