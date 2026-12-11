using MediatR;

namespace Application.Featrues.Users.Command.Login;

// طلب تسجيل الدخول باسم المستخدم وكلمة المرور، يرجع بيانات المستخدم
public record LoginUserCommand(
    string Username,
    string Password) : IRequest<LoginUserResult>;

// نتيجة تسجيل الدخول الناجح (بدون كلمة المرور)
// Role: Citizen / Driver / Admin
// CitizenId: يظهر فقط إذا كان مواطناً، DriverId: يظهر فقط إذا كان سائقاً (وإلا null)
public record LoginUserResult(
    int UserId,
    string FullName,
    string Username,
    string Role,
    int? CitizenId,
    int? DriverId);
