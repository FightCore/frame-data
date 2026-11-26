using System.ComponentModel.DataAnnotations.Schema;

namespace FightCore.Models.Timings;

/// <summary>
/// The frames where follow-up moves (like jab1 -> jab2) are possible.
/// </summary>
public class FollowUpTiming : Timing
{
    public const string Discriminator = "follow-up";
    
    /// <summary>
    /// The id of the move that you can follow up with.
    /// </summary>
    public long MoveId { get; set; }
    
    /// <summary>
    /// The name of the move that can be followed up with.
    /// </summary>
    [NotMapped]
    public string MoveName { get; set; }
}