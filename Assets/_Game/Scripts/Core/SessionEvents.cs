namespace Vertigo.WheelOfFortune.Core
{
    /// <summary>The session entered a new state; projections re-read its capabilities.</summary>
    public readonly struct SessionChanged
    {
    }

    /// <summary>The run ended successfully; its per-reward totals in the session wallet are banked.</summary>
    public readonly struct RunCompleted
    {
    }
}
