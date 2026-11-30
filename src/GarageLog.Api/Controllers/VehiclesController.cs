using GarageLog.Application.Vehicles;
using GarageLog.Application.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace GarageLog.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/vehicles")]
public sealed class VehiclesController : ControllerBase
{
    private readonly IRequestDispatcher _dispatcher;

    public VehiclesController(IRequestDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<VehicleResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var ownerId = GetOwnerId();
        var response = await _dispatcher.SendAsync(
            new GetAllVehiclesRequest(ownerId),
            cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(VehicleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var response = await _dispatcher.SendAsync(
            new GetVehicleByIdRequest(GetOwnerId(), id),
            cancellationToken);
        return response is null ? NotFound() : Ok(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(VehicleResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        CreateVehicleBody request,
        CancellationToken cancellationToken)
    {
        var response = await _dispatcher.SendAsync(
            new CreateVehicleRequest(
                GetOwnerId(),
                request.Make,
                request.Model,
                request.Year,
                request.CurrentMileage),
            cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(VehicleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateVehicleBody request,
        CancellationToken cancellationToken)
    {
        var response = await _dispatcher.SendAsync(
            new UpdateVehicleRequest(
                GetOwnerId(),
                id,
                request.Make,
                request.Model,
                request.Year,
                request.CurrentMileage),
            cancellationToken);
        return response is null ? NotFound() : Ok(response);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _dispatcher.SendAsync(
            new DeleteVehicleRequest(GetOwnerId(), id),
            cancellationToken);
        return deleted ? NoContent() : NotFound();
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
