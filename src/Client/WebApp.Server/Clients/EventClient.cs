using Dsr.Architecture.Domain.Entities;
using Dsr.Architecture.Utilities;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using WebApp.Domain.Entities;
using WebApp.Server.Config;

namespace WebApp.Server.Services;

/// <summary>
/// Client to interact with Events API endpoints
/// </summary>
/// <param name="urls"></param>
public class EventClient(HttpClient httpClient, IOptions<UrlsConfig> urls)
    : Dsr.Architecture.Infrastructure.Provider.Client(httpClient, urls.Value.ApiService)
{
    /// <summary>
    /// Gets a list of events from the Events API
    /// </summary>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public async Task<Result<List<Event>>> Get()
    {
        var response = await Get<Result<List<Event>>>(UrlsConfig.EventServices.Get());

        if ((response?.ResultCode ?? -1) == 0)
            return response!.Content ?? new([]);
        else
            throw new Exception($"Exception: {Environment.NewLine} ResultCode: {Convert.ToInt16(response?.ResultCode)}, {Environment.NewLine} Messege: {response?.ErrorMessage}");
    }

    /// <summary>
    /// Registers a new event via the Events API
    /// </summary>
    /// <param name="event"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public async Task<ResultSimple> Register(Event @event)
    {
        var response = await Post<Event, ResultSimple>(UrlsConfig.EventServices.Register(), @event);

        if ((response?.ResultCode ?? -1) == 0)
            return response!.Content ?? new();
        else
            throw new Exception($"Exception: {Environment.NewLine} ResultCode: {Convert.ToInt16(response?.ResultCode)}, {Environment.NewLine} Messege: {response?.ErrorMessage}");
    }

}