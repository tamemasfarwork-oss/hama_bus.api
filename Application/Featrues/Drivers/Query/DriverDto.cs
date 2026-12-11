namespace Application.Featrues.Drivers.Query;

// الشكل الذي نرجعه للـ API (بيانات السائق + اسم وهاتف المستخدم المرتبط)
public record DriverDto(
    int DriverId,
    int UserId,
    string FullName,
    string PhoneNumber,
    string DriverType,
    string LicenseNumber,
    DateOnly LicenseExpiry,
    string BadgeNumber,
    string ShiftStatus);
