namespace WebApp.Server.Config;

/// <summary>
/// Configuration class for service URLs.
/// </summary>
public class UrlsConfig
{
    /// <summary>
    /// The base URL of the API service.
    /// </summary>
    public required string ApiService { get; set; }

    /// <summary>
    /// The base URL of the clients service.
    /// </summary>
    public class EventServices
    {
        public static string Get() => $"/Event/Get";
        public static string Register() => $"/Event/Register";

    }

    /// <summary>
    /// The base URL of the inventory service.
    /// </summary>
    public class ReservationServices
    {
        public static string Register() => $"/Reservation/Register";
        public static string Confirm(Guid id) => $"/Reservation/Confirm/{id}"; 

    }

    /// <summary>
    /// The base URL of the products service.
    /// </summary>
    public class TicketServices
    {
        public static string Validate(Guid uniqueCode) => $"/Ticket/Validate/{uniqueCode}"; 
    }
}

