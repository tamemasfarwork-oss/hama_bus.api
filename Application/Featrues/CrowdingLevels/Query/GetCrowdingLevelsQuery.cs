using MediatR;

namespace Application.Featrues.CrowdingLevels.Query;

// طلب جلب كل مستويات الزحمة لعرضها أمام السائق (record بدون خصائص)
public record GetCrowdingLevelsQuery : IRequest<List<CrowdingLevelDto>>;
