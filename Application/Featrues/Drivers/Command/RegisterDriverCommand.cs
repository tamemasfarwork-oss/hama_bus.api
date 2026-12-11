using Application.Featrues.Users.Common;
using MediatR;

namespace Application.Featrues.Drivers.Command;

// طلب إنشاء حساب سائق (للأدمن فقط): ينشئ المستخدم (دور Driver) وسجل السائق معاً في عملية واحدة
// DriverType: نوع السائق | LicenseNumber: رقم الرخصة (فريد) | LicenseExpiry: تاريخ انتهاء الرخصة
// BadgeNumber: رقم الشارة (فريد) | ShiftStatus: حالة الدوام، الافتراضي OffDuty
public record RegisterDriverCommand(
    string FullName,
    DateOnly DateOfBirth,
    string Gmail,
    string Username,
    string PhoneNumber,
    string Password,
    string DriverType,
    string LicenseNumber,
    DateOnly LicenseExpiry,
    string BadgeNumber,
    string ShiftStatus = "OffDuty") : IRequest<RegisterDriverResult>, IUserRegistration;

// نتيجة التسجيل: رقم المستخدم ورقم السائق
public record RegisterDriverResult(int UserId, int DriverId);
