using Application.Featrues.Users.Command.Login;
using Application.Featrues.Users.Command.Register;
using Application.Featrues.Users.Command.RegisterAdmin;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace hama_bus.Controllers;

[ApiController]
[Route("api")]
public class UsersController : ControllerBase
{
    // الـ Mediator: نقطة الإرسال الوحيدة للطلبات نحو طبقة الـ Application
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // POST api/RegisterUser : تسجيل مواطن جديد (الدور Citizen دائماً)
    [HttpPost("RegisterUser")]
    public async Task<ActionResult<RegisterUserResult>> Register(RegisterUserCommand command, CancellationToken ct)
    {
        // إرسال الأمر للـ Handler وانتظار رقم المستخدم ورقم المواطن
        return Ok(await _mediator.Send(command, ct));
    }

    // POST api/RegisterAdmin : إنشاء حساب أدمن (للأدمن، الحماية لاحقاً)
    [HttpPost("RegisterAdmin")]
    public async Task<IActionResult> RegisterAdmin(RegisterAdminCommand command, CancellationToken ct)
    {
        var id = await _mediator.Send(command, ct);
        return Ok(new { userId = id });
    }

    // POST api/LoginUser : تسجيل الدخول
    [HttpPost("LoginUser")]
    public async Task<ActionResult<LoginUserResult>> Login(LoginUserCommand command, CancellationToken ct)
    {
        // إرسال الأمر للـ Handler وإرجاع بيانات المستخدم عند النجاح
        return Ok(await _mediator.Send(command, ct));
    }
}
