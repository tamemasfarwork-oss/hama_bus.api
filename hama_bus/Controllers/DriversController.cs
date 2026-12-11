using Application.Featrues.Drivers.Command;
using Application.Featrues.Drivers.Query;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace hama_bus.Controllers;

[ApiController]
[Route("api")]
public class DriversController : ControllerBase
{
    // الـ Mediator: نقطة الإرسال الوحيدة للطلبات نحو طبقة الـ Application
    private readonly IMediator _mediator;

    public DriversController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // POST api/RegisterDriver : تسجيل سائق جديد (للأدمن، الحماية لاحقاً)
    [HttpPost("RegisterDriver")]
    public async Task<ActionResult<RegisterDriverResult>> Register(RegisterDriverCommand command, CancellationToken ct)
    {
        return Ok(await _mediator.Send(command, ct));
    }

    // GET api/GetAllDrivers : جلب كل السائقين
    [HttpGet("GetAllDrivers")]
    public async Task<ActionResult<List<DriverDto>>> GetAll(CancellationToken ct)
    {
        return Ok(await _mediator.Send(new GetDriversQuery(), ct));
    }
}
