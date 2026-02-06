using Dsr.Architecture.Utilities.TryCatch;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebApp.Domain.Entities;
using WebApp.Server.Services;

namespace WebApp.Server.Controllers;

[ApiController]
[Route("[controller]")]
public class ReservationController(ReservationClient client, ILogger<ReservationClient> logger) : ControllerBase
{
    // Client instance to interact with the Events API
    private readonly ReservationClient _client = client;

    // Logger instance for logging information and errors
    private readonly ILogger<ReservationClient> _logger = logger;

    /// <summary>
    /// Registers a new reservation.
    /// </summary>
    /// <param name="request">The request containing the reservation details.</param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the registration.</returns>
    [HttpPost]
    [Route("Register")]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    [ProducesResponseType((int)HttpStatusCode.Created)]
    public async Task<IActionResult?> Register([FromBody] Reservation request)
        => await this.Try<IActionResult>(
                async () => ModelState.IsValid ?
                StatusCode((int)HttpStatusCode.Created, await _client.Register(request))
                : BadRequest()
            ).Catch(HttpErrorHandler).Apply();

    /// <summary>
    /// Confirms an existing reservation.
    /// </summary>
    /// <param name="reservationId">The unique identifier of the reservation to confirm.</param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the confirmation.</returns>
    [HttpPost]
    [Route("Confirm/{reservationId:guid}")]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    public async Task<IActionResult?> Confirm(Guid reservationId)
        => await this.Try<IActionResult>(
                async () => ModelState.IsValid ?
                Ok(await _client.Confirm(reservationId))
                : BadRequest()
            ).Catch(HttpErrorHandler).Apply();

    private async Task<IActionResult?> HttpErrorHandler(Exception e) => await Task.FromResult(StatusCode((int)HttpStatusCode.InternalServerError, $"An error has occurred, contact the administrator! {e}"));

}

