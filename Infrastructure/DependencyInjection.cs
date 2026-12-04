using Application.IRepo;
using Application.IServices;
using Infrastructure.appdbcontext;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    // تسجيل كل خدمات طبقة الـ Infrastructure (الداتا بيس + الخدمات)
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // تسجيل الـ AppDbContext مع الاتصال بـ SQL Server
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // عند طلب IAppDbContext نعطي نفس الـ AppDbContext المسجل أعلاه
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        // خدمة تشفير كلمات المرور
        services.AddSingleton<IPasswordHasher, PasswordHasher>();

        return services;
    }
}
