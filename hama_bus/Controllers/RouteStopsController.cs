using Application.Featrues.RouteStops.Command;
using Application.Featrues.RouteStops.Query;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace hama_bus.Controllers;

[ApiController]
[Route("api")]
public class RouteStopsController : ControllerBase
{
    // الـ Mediator: نقطة الإرسال الوحيدة للطلبات نحو طبقة الـ Application
    private readonly IMediator _mediator;

    public RouteStopsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // POST api/CreateRouteStop : ربط محطة بخط (يستقبل routeId و stopId فقط)
    [HttpPost("CreateRouteStop")]
    public async Task<IActionResult> Create(CreateRouteStopCommand command, CancellationToken ct)
    {
        // إرسال الأمر للـ Handler المناسب وانتظار رقم السجل
        var id = await _mediator.Send(command, ct);
        return Ok(new { routeStopsId = id });
    }

    // GET api/GetRouteStopsByRoute/{routeId} : جلب محطات خط معين مرتبة (مع الاسم والإحداثيات للخريطة)
    [HttpGet("GetRouteStopsByRoute/{routeId:int}")]
    public async Task<ActionResult<List<RouteStopDto>>> GetByRoute(int routeId, CancellationToken ct)
    {
        // إرسال طلب الجلب للـ Handler وإرجاع النتيجة
        return Ok(await _mediator.Send(new GetRouteStopsQuery(routeId), ct));
    }
}
