using Application.Featrues.Stops.Command;
using Application.Featrues.Stops.Query;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace hama_bus.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StopsController : ControllerBase
{
    // الـ Mediator: نقطة الإرسال الوحيدة للطلبات نحو طبقة الـ Application
    private readonly IMediator _mediator;

    public StopsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // POST api/stops : إضافة محطة جديدة
    [HttpPost]
    public async Task<IActionResult> Create(CreateStopCommand command, CancellationToken ct)
    {
        // إرسال الأمر للـ Handler المناسب وانتظار رقم المحطة
        var id = await _mediator.Send(command, ct);
        return Ok(new { stopId = id });
    }

    // GET api/stops : جلب كل المحطات
    [HttpGet]
    public async Task<ActionResult<List<StopDto>>> GetAll(CancellationToken ct)
    {
        // إرسال طلب الجلب للـ Handler وإرجاع النتيجة
        return Ok(await _mediator.Send(new GetStopsQuery(), ct));
    }
}
