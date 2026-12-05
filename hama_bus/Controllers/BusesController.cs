using Application.Featrues.Buses.Command;
using Application.Featrues.Buses.Query;
using Application.Featrues.Buses.Query.CountBuses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace hama_bus.Controllers;

[ApiController]
[Route("api")]
public class BusesController : ControllerBase
{
    // الـ Mediator: نقطة الإرسال الوحيدة للطلبات نحو طبقة الـ Application
    private readonly IMediator _mediator;

    public BusesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // POST api/CreateBus : إضافة باص جديد
    [HttpPost("CreateBus")]
    public async Task<IActionResult> Create(CreateBusCommand command, CancellationToken ct)
    {
        // إرسال الأمر للـ Handler المناسب وانتظار رقم الباص
        var id = await _mediator.Send(command, ct);
        return Ok(new { busId = id });
    }

    // GET api/GetAllBuses : جلب كل الباصات
    [HttpGet("GetAllBuses")]
    public async Task<ActionResult<List<BusDto>>> GetAll(CancellationToken ct)
    {
        // إرسال طلب الجلب للـ Handler وإرجاع النتيجة
        return Ok(await _mediator.Send(new GetBusesQuery(), ct));
    }

    // GET api/CountBuses : إجمالي عدد الباصات (لكرت "إجمالي الباصات" بلوحة الأدمن)
    [HttpGet("CountBuses")]
    public async Task<ActionResult<CountBusesDto>> Count(CancellationToken ct)
    {
        return Ok(await _mediator.Send(new CountBusesQuery(), ct));
    }
}
