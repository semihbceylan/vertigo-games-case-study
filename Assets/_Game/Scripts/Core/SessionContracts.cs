using System.Collections.Generic;

namespace Vertigo.WheelOfFortune.Core
{
    /// <summary>What the current state accepts.</summary>
    public interface ISessionCapabilities
    {
        bool IsSpinAllowed { get; }
        bool IsLeaveAllowed { get; }
        bool IsRestartAllowed { get; }
        bool IsReviveAllowed { get; }
    }

    /// <summary>Player commands; each is accepted only when its capability is true.</summary>
    public interface ISessionCommands : ISessionCapabilities
    {
        void BeginSpin();
        void Leave();
        void Restart();
        bool TryRevive();
    }

    /// <summary>Read-only run data for presentation.</summary>
    public interface ISessionSnapshot : ISessionCapabilities
    {
        int Zone { get; }
        bool IsZoneTransitioning { get; }
        ZoneWheel CurrentWheel { get; }
        IReadOnlyDictionary<string, long> RunRewards { get; }
    }

    /// <summary>The revive offered after a bomb.</summary>
    public interface IReviveOffer
    {
        long ReviveCost { get; }
        int RevivesRemaining { get; }
        IReadOnlyDictionary<string, long> RecoverableRewards { get; }
    }
}
