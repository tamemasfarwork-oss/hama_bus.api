using Application.Featrues.Users.Common;
using Application.IRepo;
using Application.IServices;
using MediatR;

namespace Application.Featrues.Users.Command.RegisterAdmin;

// ينفذ طلب إنشاء حساب أدمن ويحفظه في الداتا بيس
public class RegisterAdminHandler : IRequestHandler<RegisterAdminCommand, int>
{
    private readonly IAppDbContext _context;
    private readonly IPasswordHasher _hasher;

    public RegisterAdminHandler(IAppDbContext context, IPasswordHasher hasher)
    {
        _context = context;
        _hasher = hasher;
    }

    public async Task<int> Handle(RegisterAdminCommand command, CancellationToken ct)
    {
        // الدور دائماً Admin
        var user = UserFactory.Create(command, _hasher, Roles.Admin);

        _context.Users.Add(user);
        await _context.SaveChangesAsync(ct);

        return user.UserId;
    }
}
