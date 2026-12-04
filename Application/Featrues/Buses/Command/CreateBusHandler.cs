using Application.IRepo;
using Domin.Entities;
using MediatR;

namespace Application.Featrues.Buses.Command;

// ينفذ طلب إضافة باص ويحفظه في الداتا بيس
public class CreateBusHandler : IRequestHandler<CreateBusCommand, int>
{
    // الاتصال بالداتا بيس عبر الواجهة (Dependency Injection)
    private readonly IAppDbContext _context;

    public CreateBusHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateBusCommand command, CancellationToken ct)
    {
        // بناء كائن الباص من بيانات الطلب (مع إزالة الفراغات الزائدة)
        var bus = new Bus
        {
            Model = command.Model.Trim(),
            PlateNumber = command.PlateNumber.Trim(),
            Capacity = command.Capacity,
            Status = command.Status.Trim()
        };

        // إضافة الباص للـ Context
        _context.Buses.Add(bus);

        // إرسال الطلب للداتا بيس وحفظ الباص
        await _context.SaveChangesAsync(ct);

        // إرجاع رقم الباص الذي تم توليده
        return bus.BusId;
    }
}
