using MediatR;

namespace Application.Featrues.Routes.Query;

// طلب جلب كل الخطوط الموجودة (record بدون خصائص)
public record GetRoutesQuery : IRequest<List<RouteDto>>;
