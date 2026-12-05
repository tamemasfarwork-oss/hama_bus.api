using Application.Featrues.Stops.Command;
using Application.Featrues.Stops.Query;
using Application.Featrues.Stops.Query.SearchStops;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace hama_bus.Controllers;

[ApiController]
[Route("api")]
public class StopsController : ControllerBase
{
    // الـ Mediator: نقطة الإرسال الوحيدة للطلبات نحو طبقة الـ Application
    private readonly IMediator _mediator;

    public StopsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // POST api/CreateStop : إضافة محطة جديدة
    [HttpPost("CreateStop")]
    public async Task<IActionResult> Create(CreateStopCommand command, CancellationToken ct)
    {
        // إرسال الأمر للـ Handler المناسب وانتظار رقم المحطة
        var id = await _mediator.Send(command, ct);
        return Ok(new { stopId = id });
    }

    // GET api/GetAllStops : جلب كل المحطات
    [HttpGet("GetAllStops")]
    public async Task<ActionResult<List<StopDto>>> GetAll(CancellationToken ct)
    {
        // إرسال طلب الجلب للـ Handler وإرجاع النتيجة
        return Ok(await _mediator.Send(new GetStopsQuery(), ct));
    }

    // GET api/SearchStops?term=ساحة : البحث عن المحطات باسمها أو أسمائها البديلة (لمربع البحث عند الأدمن)
    [HttpGet("SearchStops")]
    public async Task<ActionResult<List<SearchStopDto>>> Search([FromQuery] string? term, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new SearchStopsQuery(term ?? string.Empty), ct));
    }
}
