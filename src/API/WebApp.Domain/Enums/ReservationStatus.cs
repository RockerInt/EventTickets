using System.ComponentModel;

namespace WebApp.Domain.Enums;

/// <summary>
/// Represents the possible statuses of a reservation.
/// </summary>
public enum ReservationStatus
{
    /// <summary>
    /// The reservation is pending.
    /// </summary>
    [Description("Pending")]
    Pending = 1,
    /// <summary>
    /// The reservation has been confirmed.
    /// </summary>
    [Description("Confirmed")]
    Confirmed = 2,
    /// <summary>
    /// The reservation has been expired.
    /// </summary>
    [Description("Expired")]
    Expired = 3,
    /// <summary>
    /// The reservation has been cancelled.
    /// </summary>
    [Description("Cancelled")]
    Cancelled = 4,
}