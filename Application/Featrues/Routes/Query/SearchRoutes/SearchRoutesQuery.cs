using MediatR;

namespace Application.Featrues.Routes.Query.SearchRoutes;

// طلب البحث عن الخطوط باسم الخط أو كوده (يرجع الخطوط المطابقة فقط)
// Term: النص المكتوب بمربع البحث، يطابق أي جزء من اسم الخط أو كوده
public record SearchRoutesQuery(string Term) : IRequest<List<SearchRouteDto>>;
