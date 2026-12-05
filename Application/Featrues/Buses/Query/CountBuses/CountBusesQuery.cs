using MediatR;

namespace Application.Featrues.Buses.Query.CountBuses;

// طلب عدّ الباصات الموجودة (record بدون خصائص)
public record CountBusesQuery : IRequest<CountBusesDto>;
