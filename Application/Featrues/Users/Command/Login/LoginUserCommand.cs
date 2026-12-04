using MediatR;

namespace Application.Featrues.Users.Command.Login;

// طلب تسجيل الدخول باسم المستخدم وكلمة المرور، يرجع بيانات المستخدم
public record LoginUserCommand(
    string Username,
    string Password) : IRequest<LoginUserResult>;

// نتيجة تسجيل الدخول الناجح (بدون كلمة المرور)
public record LoginUserResult(
    int UserId,
    string FullName,
    string Username,
    string Role);
