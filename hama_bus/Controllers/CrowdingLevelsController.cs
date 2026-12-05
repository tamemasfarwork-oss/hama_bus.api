using Application.Featrues.CrowdingLevels.Query;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace hama_bus.Controllers;

[ApiController]
[Route("api")]
public class CrowdingLevelsController : ControllerBase
{
    // الـ Mediator: نقطة الإرسال الوحيدة للطلبات نحو طبقة الـ Application
    private readonly IMediator _mediator;

    public CrowdingLevelsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // GET api/GetAllCrowdingLevels : جلب مستويات الزحمة لعرضها أمام السائق
    [HttpGet("GetAllCrowdingLevels")]
    public async Task<ActionResult<List<CrowdingLevelDto>>> GetAll(CancellationToken ct)
    {
        // إرسال طلب الجلب للـ Handler وإرجاع النتيجة
        return Ok(await _mediator.Send(new GetCrowdingLevelsQuery(), ct));
    }
}
