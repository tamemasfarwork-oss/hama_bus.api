using Application.Featrues.Crowding.Command.LogCrowding;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace hama_bus.Controllers;

[ApiController]
[Route("api")]
public class CrowdingController : ControllerBase
{
    // الـ Mediator: نقطة الإرسال الوحيدة للطلبات نحو طبقة الـ Application
    private readonly IMediator _mediator;

    public CrowdingController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // POST api/LogCrowding : السائق يسجّل مستوى الزحمة (يقبل الإرسال المتأخر من الأوفلاين، ولا يكرر السجل)
    [HttpPost("LogCrowding")]
    public async Task<ActionResult<LogCrowdingResult>> Log(LogCrowdingCommand command, CancellationToken ct)
    {
        // إرسال الأمر للـ Handler وإرجاع رقم السجل وهل كان مسجلاً مسبقاً
        return Ok(await _mediator.Send(command, ct));
    }
}
