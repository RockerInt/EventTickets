using Dsr.Architecture.Domain.Interfaces;

namespace WebApp.Domain.Interfaces.Domain.Entities;

/// <summary>
/// Represents an event in the sales system.
/// </summary>
public interface IEvent : IEntity<Guid>
{
    /// <summary>
    /// Gets or sets the name of the event.
    /// </summary>
    public string Name { get; set; }
    /// <summary>
    /// Gets or sets the total capacity of the event.
    /// </summary>
    public int TotalCapacity { get; set; }
    /// <summary>
    /// Gets or sets the available capacity of the event.
    /// </summary>
    public int AvailableCapacity { get; set; }
}

