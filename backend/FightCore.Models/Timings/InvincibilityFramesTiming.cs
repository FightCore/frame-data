namespace FightCore.Models.Timings;

/// <summary>
/// The moment within the move when the character is invincible
/// </summary>
public class InvincibilityFramesTiming : Timing
{
    public const string Discriminator = "invincibility-frames";
    
    /// <summary>
    /// The part of the character that gets the invisibility frames.
    /// </summary>
    public string Part { get; set; }
}