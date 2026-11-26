namespace FightCore.Models.Timings;

/// <summary>
/// The timing when a move starts absorbing projectiles.
/// </summary>
public class AbsorbTiming : Timing
{
    public const string Discriminator = "absorb";
}