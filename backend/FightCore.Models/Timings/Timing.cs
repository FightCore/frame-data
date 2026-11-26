using FightCore.Models.Base;

namespace FightCore.Models.Timings;

/// <summary>
/// Describes an event that happens during the move.
/// </summary>
public abstract class Timing : Entity
{
    /// <summary>
    /// The frame at which the event starts.
    /// </summary>
    public int Start { get; set; }
    
    /// <summary>
    /// The frame at which the event ends.
    /// </summary>
    public int End { get; set; }
    
    /// <summary>
    /// The (optional) name of the event
    /// </summary>
    public string Name { get; set; }
}