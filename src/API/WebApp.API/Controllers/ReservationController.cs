using Dsr.Architecture.Domain.Entities;
using Dsr.Architecture.Utilities.TryCatch;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebApp.Domain.Entities;
using WebApp.Domain.Interfaces.Application.UseCases.Commands;

namespace WebApp.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ReservationController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator; 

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
                StatusCode((int)HttpStatusCode.Created, await _mediator.Send(new RegisterReservationUseCase(request)))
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
                Ok(await _mediator.Send(new ConfirmReservationUseCase(reservationId)))
                : BadRequest()
            ).Catch(HttpErrorHandler).Apply();

    private async Task<IActionResult?> HttpErrorHandler(Exception e) => await Task.FromResult(StatusCode((int)HttpStatusCode.InternalServerError, $"An error has occurred, contact the administrator! {e}"));

}

