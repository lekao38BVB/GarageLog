using GarageLog.Application.Abstractions;
using GarageLog.Domain.Abstractions;
using GarageLog.Domain.Entities;

namespace GarageLog.Application.Vehicles;

public sealed class GetAllVehiclesHandler(IVehicleRepository vehicles)
    : IRequestHandler<GetAllVehiclesRequest, IReadOnlyList<VehicleResponse>>
{
    public async Task<IReadOnlyList<VehicleResponse>> HandleAsync(
        GetAllVehiclesRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await vehicles.GetAllByOwnerAsync(request.OwnerId, cancellationToken);
        return result.Select(VehicleResponse.From).ToList();
    }
}

public sealed class GetVehicleByIdHandler(IVehicleRepository vehicles)
    : IRequestHandler<GetVehicleByIdRequest, VehicleResponse?>
{
    public async Task<VehicleResponse?> HandleAsync(
        GetVehicleByIdRequest request,
        CancellationToken cancellationToken = default)
    {
        var vehicle = await vehicles.GetByIdAsync(
            request.OwnerId,
            request.VehicleId,
            cancellationToken);

        return vehicle is null ? null : VehicleResponse.From(vehicle);
    }
}

public sealed class CreateVehicleHandler(IVehicleRepository vehicles)
    : IRequestHandler<CreateVehicleRequest, VehicleResponse>
{
    public async Task<VehicleResponse> HandleAsync(
        CreateVehicleRequest request,
        CancellationToken cancellationToken = default)
    {
        var vehicle = Vehicle.Create(
            Guid.NewGuid(),
            request.OwnerId,
            request.Make,
            request.Model,
            request.Year,
            request.CurrentMileage);

        await vehicles.AddAsync(vehicle, cancellationToken);
        return VehicleResponse.From(vehicle);
    }
}

public sealed class UpdateVehicleHandler(IVehicleRepository vehicles)
    : IRequestHandler<UpdateVehicleRequest, VehicleResponse?>
{
    public async Task<VehicleResponse?> HandleAsync(
        UpdateVehicleRequest request,
        CancellationToken cancellationToken = default)
    {
        var vehicle = await vehicles.GetByIdAsync(
            request.OwnerId,
            request.VehicleId,
            cancellationToken);

        if (vehicle is null)
        {
            return null;
        }

        vehicle.UpdateDetails(
            request.Make,
            request.Model,
            request.Year,
            request.CurrentMileage);
        await vehicles.UpdateAsync(vehicle, cancellationToken);

        return VehicleResponse.From(vehicle);
    }
}

public sealed class DeleteVehicleHandler(IVehicleRepository vehicles)
    : IRequestHandler<DeleteVehicleRequest, bool>
{
    public Task<bool> HandleAsync(
        DeleteVehicleRequest request,
        CancellationToken cancellationToken = default) =>
        vehicles.SoftDeleteAsync(request.OwnerId, request.VehicleId, cancellationToken);
}
