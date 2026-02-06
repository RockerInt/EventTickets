using Dsr.Architecture.Domain.Entities;
using Dsr.Architecture.Utilities;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using WebApp.Domain.Entities;
using WebApp.Server.Config;

namespace WebApp.Server.Services;

/// <summary>
/// Client to interact with Products API endpoints
/// </summary>
/// <param name="httpClient"></param>
/// <param name="urls"></param>
public class TicketClient(HttpClient httpClient, IOptions<UrlsConfig> urls) 
    : Dsr.Architecture.Infrastructure.Provider.Client(httpClient, urls.Value.ApiService)
{
    /// <summary>
    /// Gets a list of tickets from the Tickets API
    /// </summary>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public async Task<ResultSimple> Validate(Guid uniqueCode)
    {
        var response = await Get<ResultSimple>(UrlsConfig.TicketServices.Validate(uniqueCode));

        if ((response?.ResultCode ?? -1) == 0)
            return response!.Content ?? new();
        else
            throw new Exception($"Exception: {Environment.NewLine} ResultCode: {Convert.ToInt16(response?.ResultCode)}, {Environment.NewLine} Messege: {response?.ErrorMessage}");
    }

}