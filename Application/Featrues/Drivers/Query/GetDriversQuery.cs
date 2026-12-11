using MediatR;

namespace Application.Featrues.Drivers.Query;

// طلب جلب كل السائقين (record بدون خصائص)
public record GetDriversQuery : IRequest<List<DriverDto>>;
