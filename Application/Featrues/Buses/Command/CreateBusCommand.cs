using MediatR;

namespace Application.Featrues.Buses.Command;

// طلب إضافة باص جديد (record غير قابل للتعديل)، يرجع رقم الباص (BusId) بعد الحفظ
// Model: موديل الباص | PlateNumber: رقم اللوحة (فريد) | Capacity: عدد الركاب الأقصى | Status: الحالة، الافتراضي Active
public record CreateBusCommand(
    string Model,
    string PlateNumber,
    int Capacity,
    string Status = "Active") : IRequest<int>;
