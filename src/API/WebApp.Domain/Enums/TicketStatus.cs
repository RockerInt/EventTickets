using System.ComponentModel;

namespace WebApp.Domain.Enums;

/// <summary>
/// Represents the possible statuses of a ticket.
/// </summary>
public enum TicketStatus
{
    /// <summary>
    /// The ticket is valid.
    /// </summary>
    [Description("Valid")]
    Valid = 1,
    /// <summary>
    /// The ticket has been used.
    /// </summary>
    [Description("Used")]
    Used = 2,
    /// <summary>
    /// The ticket has been cancelled.
    /// </summary>
    [Description("Cancelled")]
    Cancelled = 3,
}