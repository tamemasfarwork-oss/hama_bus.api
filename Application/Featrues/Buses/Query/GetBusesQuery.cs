using MediatR;

namespace Application.Featrues.Buses.Query;

// طلب جلب كل الباصات الموجودة (record بدون خصائص)
public record GetBusesQuery : IRequest<List<BusDto>>;
