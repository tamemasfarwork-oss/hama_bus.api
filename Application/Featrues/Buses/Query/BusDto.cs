namespace Application.Featrues.Buses.Query;

// الشكل الذي نرجعه للـ API (record بدل إرجاع كيان الداتا بيس مباشرة)
public record BusDto(
    int BusId,
    string Model,
    string PlateNumber,
    int Capacity,
    string Status);
