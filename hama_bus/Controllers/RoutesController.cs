using Application.Featrues.Routes.Command;
using Application.Featrues.Routes.Query;
using Application.Featrues.Routes.Query.SearchRoutes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace hama_bus.Controllers;

[ApiController]
[Route("api")]
public class RoutesController : ControllerBase
{
    // الـ Mediator: نقطة الإرسال الوحيدة للطلبات نحو طبقة الـ Application
    private readonly IMediator _mediator;

    public RoutesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // POST api/CreateRoute : إضافة خط جديد
    [HttpPost("CreateRoute")]
    public async Task<IActionResult> Create(CreateRouteCommand command, CancellationToken ct)
    {
        // إرسال الأمر للـ Handler المناسب وانتظار رقم الخط
        var id = await _mediator.Send(command, ct);
        return Ok(new { routeId = id });
    }

    // GET api/GetAllRoutes : جلب كل الخطوط
    [HttpGet("GetAllRoutes")]
    public async Task<ActionResult<List<RouteDto>>> GetAll(CancellationToken ct)
    {
        // إرسال طلب الجلب للـ Handler وإرجاع النتيجة
        return Ok(await _mediator.Send(new GetRoutesQuery(), ct));
    }

    // GET api/SearchRoutes?term=حلب : البحث عن الخطوط باسم الخط أو كوده (للمربع البحث عند الأدمن)
    [HttpGet("SearchRoutes")]
    public async Task<ActionResult<List<SearchRouteDto>>> Search([FromQuery] string? term, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new SearchRoutesQuery(term ?? string.Empty), ct));
    }
}
