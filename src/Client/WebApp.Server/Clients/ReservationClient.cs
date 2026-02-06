using Dsr.Architecture.Domain.Entities;
using Dsr.Architecture.Utilities;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using WebApp.Domain.Entities;
using WebApp.Server.Config;

namespace WebApp.Server.Services;

/// <summary>
/// Client to interact with Inventory API endpoints
/// </summary>
/// <param name="urls"></param>
public class ReservationClient(HttpClient httpClient, IOptions<UrlsConfig> urls) 
:    Dsr.Architecture.Infrastructure.Provider.Client(httpClient, urls.Value.ApiService)
{
    /// <summary>
    /// Registers a new reservation via the Reservation API
    /// </summary>
    /// <param name="reservation"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public async Task<ResultSimple> Register(Reservation reservation)
    {
        var response = await Post<Reservation, ResultSimple>(UrlsConfig.ReservationServices.Register(), reservation);

        if ((response?.ResultCode ?? -1) == 0)
            return response!.Content ?? new();
        else
            throw new Exception($"Exception: {Environment.NewLine} ResultCode: {Convert.ToInt16(response?.ResultCode)}, {Environment.NewLine} Messege: {response?.ErrorMessage}");
    }

    /// <summary>
    /// Confirms a reservation via the Reservation API
    /// </summary>
    /// <param name="reservationId"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public async Task<ResultSimple> Confirm(Guid reservationId)
    {
        var response = await Post<Guid, ResultSimple>(UrlsConfig.ReservationServices.Confirm(reservationId), reservationId);

        if ((response?.ResultCode ?? -1) == 0)
            return response!.Content ?? new();
        else
            throw new Exception($"Exception: {Environment.NewLine} ResultCode: {Convert.ToInt16(response?.ResultCode)}, {Environment.NewLine} Messege: {response?.ErrorMessage}");
    }
}