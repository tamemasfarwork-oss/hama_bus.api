using Application.Featrues.Buses.Command;
using Application.Featrues.Buses.Query;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace hama_bus.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BusesController : ControllerBase
{
    // الـ Mediator: نقطة الإرسال الوحيدة للطلبات نحو طبقة الـ Application
    private readonly IMediator _mediator;

    public BusesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // POST api/buses : إضافة باص جديد
    [HttpPost]
    public async Task<IActionResult> Create(CreateBusCommand command, CancellationToken ct)
    {
        // إرسال الأمر للـ Handler المناسب وانتظار رقم الباص
        var id = await _mediator.Send(command, ct);
        return Ok(new { busId = id });
    }

    // GET api/buses : جلب كل الباصات
    [HttpGet]
    public async Task<ActionResult<List<BusDto>>> GetAll(CancellationToken ct)
    {
        // إرسال طلب الجلب للـ Handler وإرجاع النتيجة
        return Ok(await _mediator.Send(new GetBusesQuery(), ct));
    }
}
