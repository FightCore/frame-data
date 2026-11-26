namespace FightCore.Models.Timings;

/// <summary>
/// When a move can be jump canceled out of.
/// </summary>
public class JumpCancelTiming : Timing
{
    public const string Discriminator = "jump-cancel";
}