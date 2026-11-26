namespace FightCore.Models.Timings;

/// <summary>
/// Any custom timing that doesn't fit the format or for special cases.
/// </summary>
public class CustomTiming : Timing
{
    public const string Discriminator = "custom";
    
    public string Description { get; set; }
}