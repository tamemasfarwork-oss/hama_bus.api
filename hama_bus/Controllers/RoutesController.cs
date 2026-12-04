using Application.Featrues.Routes.Command;
using Application.Featrues.Routes.Query;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace hama_bus.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoutesController : ControllerBase
{
    // الـ Mediator: نقطة الإرسال الوحيدة للطلبات نحو طبقة الـ Application
    private readonly IMediator _mediator;

    public RoutesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // POST api/routes : إضافة خط جديد
    [HttpPost]
    public async Task<IActionResult> Create(CreateRouteCommand command, CancellationToken ct)
    {
        // إرسال الأمر للـ Handler المناسب وانتظار رقم الخط
        var id = await _mediator.Send(command, ct);
        return Ok(new { routeId = id });
    }

    // GET api/routes : جلب كل الخطوط
    [HttpGet]
    public async Task<ActionResult<List<RouteDto>>> GetAll(CancellationToken ct)
    {
        // إرسال طلب الجلب للـ Handler وإرجاع النتيجة
        return Ok(await _mediator.Send(new GetRoutesQuery(), ct));
    }
}
