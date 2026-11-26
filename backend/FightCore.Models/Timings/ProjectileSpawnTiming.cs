namespace FightCore.Models.Timings;

/// <summary>
/// Determines when a project is spawned.
/// </summary>
public class ProjectileSpawnTiming : Timing
{
    public const string Discriminator = "projectile-spawn";
    
    /// <summary>
    /// The name of the projectile that is spawned.
    /// </summary>
    /// <remarks>Not the technical name, just the popularly used one in the fan base.</remarks>
    public string ProjectileName { get; set; }
}