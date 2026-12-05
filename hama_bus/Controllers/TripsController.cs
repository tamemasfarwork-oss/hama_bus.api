using Application.Featrues.Trips.Command.EndTrip;
using Application.Featrues.Trips.Command.StartTrip;
using Application.Featrues.Trips.Command.UpdateLocation;
using Application.Featrues.Trips.Query.GetActiveTrips;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace hama_bus.Controllers;

[ApiController]
[Route("api")]
public class TripsController : ControllerBase
{
    // الـ Mediator: نقطة الإرسال الوحيدة للطلبات نحو طبقة الـ Application
    private readonly IMediator _mediator;

    public TripsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // POST api/StartTrip : زر "بدء الرحلة" عند السائق
    [HttpPost("StartTrip")]
    public async Task<ActionResult<StartTripResult>> Start(StartTripCommand command, CancellationToken ct)
    {
        // إرسال الأمر للـ Handler وإرجاع رقم الرحلة واتجاهها
        return Ok(await _mediator.Send(command, ct));
    }

    // POST api/EndTrip : زر "إنهاء الرحلة" عند السائق
    [HttpPost("EndTrip")]
    public async Task<ActionResult<EndTripResult>> End(EndTripCommand command, CancellationToken ct)
    {
        // إرسال الأمر للـ Handler وإرجاع نتيجة الإنهاء
        return Ok(await _mediator.Send(command, ct));
    }

    // POST api/UpdateTripLocation : تطبيق السائق يرسل موقع الباص كل بضع ثواني أثناء الرحلة
    [HttpPost("UpdateTripLocation")]
    public async Task<IActionResult> UpdateLocation(UpdateLocationCommand command, CancellationToken ct)
    {
        // حفظ الموقع، ونرجع 204 بدون محتوى لتقليل البيانات المنقولة
        await _mediator.Send(command, ct);
        return NoContent();
    }

    // GET api/GetActiveTrips : الرحلات الجارية مع آخر موقع (للمواطن)
    // GET api/GetActiveTrips?routeId=3 : باصات خط معين فقط
    [HttpGet("GetActiveTrips")]
    public async Task<ActionResult<List<ActiveTripDto>>> GetActive([FromQuery] int? routeId, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new GetActiveTripsQuery(routeId), ct));
    }
}
