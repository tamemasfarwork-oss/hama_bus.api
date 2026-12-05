using MediatR;

namespace Application.Featrues.Stops.Query.SearchStops;

// طلب البحث عن المحطات باسم المحطة أو أسمائها البديلة (يرجع المحطات المطابقة فقط)
// Term: النص المكتوب بمربع البحث، يطابق أي جزء من الاسم أو الأسماء البديلة
public record SearchStopsQuery(string Term) : IRequest<List<SearchStopDto>>;
