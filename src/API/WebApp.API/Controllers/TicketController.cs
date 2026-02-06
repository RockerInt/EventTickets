using Dsr.Architecture.Domain.Entities;
using Dsr.Architecture.Utilities.TryCatch;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebApp.Domain.Entities;
using WebApp.Domain.Interfaces.Application.UseCases.Queries;

namespace WebApp.API.Controllers;

/// <summary>
/// API controller for managing sales-related operations.
/// </summary>
[ApiController]
[Route("[controller]")]
public class SalesController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    /// <summary>
    /// Validates a ticket by its unique code.
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    [Route("Validate/{uniqueCode:guid}")]
    [ProducesResponseType(typeof(ResultSimple), (int)HttpStatusCode.OK)]
    public async Task<IActionResult?> Get(Guid uniqueCode) =>
        await this.Try<IActionResult>(
            async () => Ok(await _mediator.Send(new ValidateTicketUseCase(uniqueCode)))
        ).Catch(HttpErrorHandler).Apply();

    private async Task<IActionResult?> HttpErrorHandler(Exception e) => await Task.FromResult(StatusCode((int)HttpStatusCode.InternalServerError, $"An error has occurred, contact the administrator! {e}"));

}
