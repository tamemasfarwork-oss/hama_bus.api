using Application.Featrues.Users.Command.Login;
using Application.Featrues.Users.Command.Register;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace hama_bus.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    // الـ Mediator: نقطة الإرسال الوحيدة للطلبات نحو طبقة الـ Application
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // POST api/users/register : تسجيل مستخدم جديد
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserCommand command, CancellationToken ct)
    {
        // إرسال الأمر للـ Handler وانتظار رقم المستخدم
        var id = await _mediator.Send(command, ct);
        return Ok(new { userId = id });
    }

    // POST api/users/login : تسجيل الدخول
    [HttpPost("login")]
    public async Task<ActionResult<LoginUserResult>> Login(LoginUserCommand command, CancellationToken ct)
    {
        // إرسال الأمر للـ Handler وإرجاع بيانات المستخدم عند النجاح
        return Ok(await _mediator.Send(command, ct));
    }
}
