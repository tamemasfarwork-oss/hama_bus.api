using Application.Featrues.Users.Common;
using MediatR;

namespace Application.Featrues.Users.Command.RegisterAdmin;

// طلب إنشاء حساب أدمن (للأدمن فقط)، يرجع رقم المستخدم (UserId) بعد الحفظ
// الدور يُفرض Admin في الباك إند
public record RegisterAdminCommand(
    string FullName,
    DateOnly DateOfBirth,
    string Gmail,
    string Username,
    string PhoneNumber,
    string Password) : IRequest<int>, IUserRegistration;
