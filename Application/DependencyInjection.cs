using Application.Behaviors;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    // تسجيل كل خدمات طبقة الـ Application (MediatR + Validators + Behaviors)
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        // تسجيل كل الـ Handlers الموجودة في هذا الـ Assembly
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));

        // تسجيل كل الـ Validators الموجودة في هذا الـ Assembly
        services.AddValidatorsFromAssembly(assembly);

        // تشغيل الـ Validators تلقائياً قبل أي Handler
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        return services;
    }
}
