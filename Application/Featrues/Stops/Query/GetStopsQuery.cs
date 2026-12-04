using MediatR;

namespace Application.Featrues.Stops.Query;

// طلب جلب كل المحطات الموجودة (record بدون خصائص)
public record GetStopsQuery : IRequest<List<StopDto>>;
