using GarageLog.Application.Abstractions;

namespace GarageLog.Application.Vehicles;

public sealed record GetAllVehiclesRequest(Guid OwnerId)
    : IRequest<IReadOnlyList<VehicleResponse>>;

public sealed record GetVehicleByIdRequest(Guid OwnerId, Guid VehicleId)
    : IRequest<VehicleResponse?>;

public sealed record CreateVehicleRequest(
    Guid OwnerId,
    string Make,
    string Model,
    int Year,
    int CurrentMileage)
    : IRequest<VehicleResponse>;

public sealed record CreateVehicleBody(
    string Make,
    string Model,
    int Year,
    int CurrentMileage);

public sealed record UpdateVehicleRequest(
    Guid OwnerId,
    Guid VehicleId,
    string Make,
    string Model,
    int Year,
    int CurrentMileage)
    : IRequest<VehicleResponse?>;

public sealed record UpdateVehicleBody(
    string Make,
    string Model,
    int Year,
    int CurrentMileage);

public sealed record DeleteVehicleRequest(Guid OwnerId, Guid VehicleId)
    : IRequest<bool>;
