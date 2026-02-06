using Dsr.Architecture.Domain.Entities;
using Dsr.Architecture.Utilities.TryCatch;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebApp.Server.Services;

namespace WebApp.API.Controllers;

/// <summary>
/// API controller for managing sales-related operations.
/// </summary>
[ApiController]
[Route("[controller]")]
public class SalesController(TicketClient client, ILogger<TicketClient> logger) : ControllerBase
{
    // Client instance to interact with the Events API
    private readonly TicketClient _client = client;

    // Logger instance for logging information and errors
    private readonly ILogger<TicketClient> _logger = logger;

    /// <summary>
    /// Validates a ticket by its unique code.
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    [Route("Validate/{uniqueCode:guid}")]
    [ProducesResponseType(typeof(ResultSimple), (int)HttpStatusCode.OK)]
    public async Task<IActionResult?> Get(Guid uniqueCode) =>
        await this.Try<IActionResult>(
            async () => Ok(await _client.Validate(uniqueCode))
        ).Catch(HttpErrorHandler).Apply();

    private async Task<IActionResult?> HttpErrorHandler(Exception e) => await Task.FromResult(StatusCode((int)HttpStatusCode.InternalServerError, $"An error has occurred, contact the administrator! {e}"));

}
