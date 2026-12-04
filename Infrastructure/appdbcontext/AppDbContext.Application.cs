using Application.IRepo;

namespace Infrastructure.appdbcontext;

// ربط الـ AppDbContext بالواجهة IAppDbContext (في ملف منفصل حتى لا يضيع عند إعادة عمل Scaffold)
public partial class AppDbContext : IAppDbContext
{
}
