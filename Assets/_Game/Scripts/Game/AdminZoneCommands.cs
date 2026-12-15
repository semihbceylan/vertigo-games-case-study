using UnityEngine;
using Vertigo.WheelOfFortune.Core;
using Vertigo.WheelOfFortune.Data;
using Vertigo.WheelOfFortune.UI;

namespace Vertigo.WheelOfFortune.Game
{
    /// <summary>Admin zone jumps: small and large steps, and the next safe or super zone.</summary>
    [DisallowMultipleComponent]
    public sealed class AdminZoneCommands : AdminCommandGroup
    {
        #region Configuration

        [SerializeField] private UIButton _zoneBackLarge;
        [SerializeField] private UIButton _zoneBack;
        [SerializeField] private UIButton _zoneForward;
        [SerializeField] private UIButton _zoneForwardLarge;
        [SerializeField] private UIButton _nextSafe;
        [SerializeField] private UIButton _nextSuper;
        [SerializeField, Min(1)] private int _zoneStep = 1;
        [SerializeField, Min(1)] private int _largeZoneStep = 5;
        [SerializeField] private ZoneRuleDefinition _safeRule;
        [SerializeField] private ZoneRuleDefinition _superRule;

        #endregion

        #region Lifecycle

        private void OnEnable()
        {
            _zoneBackLarge.Clicked += JumpBackLarge;
            _zoneBack.Clicked += JumpBack;
            _zoneForward.Clicked += JumpForward;
            _zoneForwardLarge.Clicked += JumpForwardLarge;
            _nextSafe.Clicked += JumpToNextSafe;
            _nextSuper.Clicked += JumpToNextSuper;
        }

        private void OnDisable()
        {
            _zoneBackLarge.Clicked -= JumpBackLarge;
            _zoneBack.Clicked -= JumpBack;
            _zoneForward.Clicked -= JumpForward;
            _zoneForwardLarge.Clicked -= JumpForwardLarge;
            _nextSafe.Clicked -= JumpToNextSafe;
            _nextSuper.Clicked -= JumpToNextSuper;
        }

        #endregion

        #region Commands

        private void JumpBackLarge()
        {
            JumpBy(-_largeZoneStep);
        }

        private void JumpBack()
        {
            JumpBy(-_zoneStep);
        }

        private void JumpForward()
        {
            JumpBy(_zoneStep);
        }

        private void JumpForwardLarge()
        {
            JumpBy(_largeZoneStep);
        }

        private void JumpToNextSafe()
        {
            JumpToNext(_safeRule);
        }

        private void JumpToNextSuper()
        {
            JumpToNext(_superRule);
        }

        private void JumpBy(int delta)
        {
            if (Context != null)
            {
                Context.Session.JumpToZone(Context.Session.Zone + delta);
            }
        }

        private void JumpToNext(ZoneRuleDefinition rule)
        {
            if (Context == null)
            {
                return;
            }
            int zone = FindNext(rule);
            if (zone != ZoneRules.NO_ZONE)
            {
                Context.Session.JumpToZone(zone);
            }
        }

        private int FindNext(ZoneRuleDefinition rule)
        {
            return Context.Zones.FindNextZone(Context.Session.Zone, rule);
        }

        #endregion

        #region Panel Hooks

        public override void Refresh(bool isReady)
        {
            _zoneBackLarge.IsInteractable = isReady;
            _zoneBack.IsInteractable = isReady;
            _zoneForward.IsInteractable = isReady;
            _zoneForwardLarge.IsInteractable = isReady;
            _nextSafe.IsInteractable = isReady && FindNext(_safeRule) != ZoneRules.NO_ZONE;
            _nextSuper.IsInteractable = isReady && FindNext(_superRule) != ZoneRules.NO_ZONE;
        }

        #endregion

#if UNITY_EDITOR
        #region Editor Validation

        private void OnValidate()
        {
            if (!_zoneBackLarge || !_zoneBack || !_zoneForward || !_zoneForwardLarge || !_nextSafe || !_nextSuper ||
                !_safeRule || !_superRule)
            {
                Debug.LogError("AdminZoneCommands has missing serialized references.", this);
            }
        }

        #endregion
#endif
    }
}
