using Application;
using Application.Exceptions;
using FluentValidation;
using Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi; // مطلوبة لتحديد إصدار OpenAPI
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// تسجيل خدمات طبقة الـ Infrastructure (الداتا بيس + الخدمات) بسطر واحد
builder.Services.AddInfrastructure(builder.Configuration);

// تسجيل خدمات طبقة الـ Application (MediatR + Validators) بسطر واحد
builder.Services.AddApplication();

// السماح لتطبيق Angular (المنفذ 4200) بالاتصال بالـ API
builder.Services.AddCors(o => o.AddPolicy("Frontend", p =>
    p.WithOrigins("http://localhost:4200", "http://127.0.0.1:4200")
     .AllowAnyHeader()
     .AllowAnyMethod()));

// إعداد OpenAPI وتحديد الإصدار 3.0 لضمان عمل Swagger UI بدون مشاكل توافق
builder.Services.AddOpenApi(options =>
{
    options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_0;
});

var app = builder.Build();

// CORS لازم يكون أول middleware حتى تظهر هيدرز CORS حتى في ردود الأخطاء وطلبات preflight
app.UseCors("Frontend");

// تحويل أخطاء الـ Validation إلى استجابة 400 مع تفاصيل الأخطاء
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (ValidationException ex)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new ValidationProblemDetails(
            ex.Errors.GroupBy(e => e.PropertyName)
                     .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())));
    }
    catch (InvalidCredentialsException ex)
    {
        // فشل تسجيل الدخول: نرجع 401
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await context.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // تفعيل واجهة Swagger على الرابط /swagger
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });

    // واجهة Scalar على /scalar (يمكنك حذف هذا السطر إذا لم تعد بحاجة إليه)
    app.MapScalarApiReference();
}

// التحويل لـ HTTPS بيكسر طلبات preflight من Angular، فنعطّله بوضع التطوير
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseAuthorization();
app.MapControllers();

app.Run();