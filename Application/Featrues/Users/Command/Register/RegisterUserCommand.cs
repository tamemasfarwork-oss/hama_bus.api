using MediatR;

namespace Application.Featrues.Users.Command.Register;

// طلب تسجيل مستخدم جديد، يرجع رقم المستخدم (UserId) بعد الحفظ
// الدور (Role) يحدده الأدمن عند إضافة الحساب (Citizen / Driver / Admin)، والافتراضي Citizen
public record RegisterUserCommand(
    string FullName,
    DateOnly DateOfBirth,
    string Gmail,
    string Username,
    string PhoneNumber,
    string Password,
    string Role = "Citizen") : IRequest<int>;
