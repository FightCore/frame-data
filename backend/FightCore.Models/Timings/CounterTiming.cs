namespace FightCore.Models.Timings;

/// <summary>
/// The timing at which a counter is active.
/// </summary>
public class CounterTiming : Timing
{
    public const string Discriminator = "counter";
}