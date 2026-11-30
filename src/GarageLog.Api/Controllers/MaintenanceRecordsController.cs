using GarageLog.Application.Abstractions;
using GarageLog.Application.MaintenanceRecords;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace GarageLog.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/vehicles/{vehicleId:guid}/maintenance-records")]
public sealed class MaintenanceRecordsController(IRequestDispatcher dispatcher)
    : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<MaintenanceRecordResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll(
        Guid vehicleId,
        CancellationToken cancellationToken)
    {
        var response = await dispatcher.SendAsync(
            new GetMaintenanceRecordsRequest(GetOwnerId(), vehicleId),
            cancellationToken);
        return response is null ? NotFound() : Ok(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(MaintenanceRecordResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(
        Guid vehicleId,
        CreateMaintenanceRecordBody request,
        CancellationToken cancellationToken)
    {
        var response = await dispatcher.SendAsync(
            new CreateMaintenanceRecordRequest(
                GetOwnerId(),
                vehicleId,
                request.Description,
                request.Category,
                request.Cost,
                request.Mileage,
                request.ServiceDate),
            cancellationToken);

        return response is null
            ? NotFound()
            : CreatedAtAction(nameof(GetAll), new { vehicleId }, response);
    }

    private Guid GetOwnerId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        return Guid.TryParse(value, out var ownerId)
            ? ownerId
            : throw new UnauthorizedAccessException("Authenticated user id is missing.");
    }
}
