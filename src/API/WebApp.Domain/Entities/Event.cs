using Dsr.Architecture.Domain.Entities;
using WebApp.Domain.Interfaces.Domain.Entities;

namespace WebApp.Domain.Entities;

/// <summary>
/// Represents an event in the sales system.
/// </summary>
public class Event : Entity<Guid>, IEvent
{
     /// <summary>
    /// Gets or sets the name of the event.
    /// </summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>
    /// Gets or sets the total capacity of the event.
    /// </summary>
    public int TotalCapacity { get; set; }
    /// <summary>
    /// Gets or sets the available capacity of the event.
    /// </summary>
    public int AvailableCapacity { get; set; }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="Event"/> class with default values.
    /// </summary>
    public Event() : base(Guid.NewGuid())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Event"/> class with a specified ID.
    /// </summary>
    /// <param name="id"></param>
    public Event(Guid? id) : base(id ?? Guid.NewGuid())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Event"/> class with dafault values.
    /// </summary>
    /// <param name="name"></param>      
    /// <param name="totalCapacity"></param>
    /// <param name="availableCapacity"></param>
    /// <param name="id"></param>
    public Event(string name, int totalCapacity, int availableCapacity, Guid? id = null) : this(id)
        => (Name, TotalCapacity, AvailableCapacity) = (name, totalCapacity, availableCapacity);

}