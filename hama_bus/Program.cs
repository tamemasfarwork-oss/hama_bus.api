using Application;
using Application.Exceptions;
using FluentValidation;
using Infrastructure;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

// تسجيل خدمات طبقة الـ Infrastructure (الداتا بيس + الخدمات) بسطر واحد
builder.Services.AddInfrastructure(builder.Configuration);

// تسجيل خدمات طبقة الـ Application (MediatR + Validators) بسطر واحد
builder.Services.AddApplication();

builder.Services.AddOpenApi();
var app = builder.Build();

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
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
