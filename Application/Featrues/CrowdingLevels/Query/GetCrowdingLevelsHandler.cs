using Application.IRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Featrues.CrowdingLevels.Query;

// ينفذ طلب جلب مستويات الزحمة من الداتا بيس
public class GetCrowdingLevelsHandler : IRequestHandler<GetCrowdingLevelsQuery, List<CrowdingLevelDto>>
{
    // الاتصال بالداتا بيس عبر الواجهة
    private readonly IAppDbContext _context;

    public GetCrowdingLevelsHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CrowdingLevelDto>> Handle(GetCrowdingLevelsQuery query, CancellationToken ct)
    {
        return await _context.CrowdingLevels
            .AsNoTracking()                         // قراءة فقط، بدون تتبع التغييرات (أسرع)
            .OrderBy(l => l.LevelId)                // ترتيب من الأخف (1) إلى الأشد (5)
            .Select(l => new CrowdingLevelDto(      // تحويل الكيان إلى DTO
                l.LevelId,
                l.Name,
                l.Description))
            .ToListAsync(ct);                       // تنفيذ الاستعلام على الداتا بيس
    }
}
