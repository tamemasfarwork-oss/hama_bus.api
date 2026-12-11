using Application.Featrues.Users.Common;
using MediatR;

namespace Application.Featrues.Users.Command.Register;

// طلب تسجيل مواطن جديد (تسجيل عام)، يرجع رقم المستخدم (UserId) ورقم المواطن (CitizenId) بعد الحفظ
// لا يوجد حقل Role: الدور يُفرض Citizen في الباك إند، وحالة التحقق تُفرض Pending
// NoId: الرقم الوطني (فريد) | PassengerType: نوع الراكب | DocumentUrl: رابط وثيقة إثبات (اختياري)
public record RegisterUserCommand(
    string FullName,
    DateOnly DateOfBirth,
    string Gmail,
    string Username,
    string PhoneNumber,
    string Password,
    string NoId,
    string PassengerType,
    string? DocumentUrl = null) : IRequest<RegisterUserResult>, IUserRegistration;

// نتيجة التسجيل: رقم المستخدم ورقم المواطن
public record RegisterUserResult(int UserId, int CitizenId);
