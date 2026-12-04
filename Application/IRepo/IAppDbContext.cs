using Domin.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.IRepo;

// واجهة الداتا بيس: طبقة الـ Application تتعامل معها فقط، والتنفيذ الفعلي موجود في Infrastructure
public interface IAppDbContext
{
    // جدول الصعود (مسح المواطن عند صعود الباص)
    DbSet<Boarding> Boardings { get; }

    // جدول الباصات
    DbSet<Bus> Buses { get; }

    // جدول مواقع الباصات (يرسلها السائق أثناء الرحلة)
    DbSet<BusLocation> BusLocations { get; }

    // جدول المواطنين
    DbSet<Citizen> Citizens { get; }

    // جدول مستويات الزحمة (1 إلى 5)
    DbSet<CrowdingLevel> CrowdingLevels { get; }

    // جدول السائقين
    DbSet<Driver> Drivers { get; }

    // جدول الخطوط
    DbSet<Route> Routes { get; }

    // جدول الربط بين الخطوط والمحطات (مع ترتيب المحطة)
    DbSet<RouteStop> RouteStops { get; }

    // جدول المحطات
    DbSet<Stop> Stops { get; }

    // جدول الرحلات
    DbSet<Trip> Trips { get; }

    // جدول سجلات الازدحام للرحلات
    DbSet<TripCrowdingLog> TripCrowdingLogs { get; }

    // جدول المستخدمين
    DbSet<User> Users { get; }

    // حفظ التغييرات في قاعدة البيانات
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
