using System;
using UnityEngine;
using Vertigo.WheelOfFortune.Core;
using Vertigo.WheelOfFortune.Data;
using Vertigo.WheelOfFortune.UI;
using Vertigo.WheelOfFortune.Wheel;

namespace Vertigo.WheelOfFortune.Game
{
    /// <summary>
    /// Plays what the session asks for and reports completion through the supplied callbacks.
    /// It never decides flow: the session's state objects do.
    /// </summary>
    public sealed class SessionPresenter : ISessionPresentation
    {
        #region Construction

        private readonly ZoneCatalog _zones;
        private readonly IWheelView _wheel;
        private readonly IWheelSpinPresentation _spinner;
        private readonly IZoneTransitionView _zoneTransition;
        private readonly ILossPanelView _lossPanel;
        private readonly IResultsPanelView _results;
        private readonly IRewardPresentation _rewards;
        private readonly IWheelTransition _transition;
        private readonly IWheelVisualPresenter _visuals;
        private readonly IRewardCatalog _catalog;
        private readonly IRewardRowBuilder _rows;
        private readonly IBombImpact _bombImpact;
        private readonly ICurrencyHudView _currencyHud;
        private readonly Vector2 _wheelHome;
        private readonly Action<IWheelDisc> _populateIncoming;
        private readonly Action _finishZoneTransition;
        private readonly Action _openLossPanel;
        private ISessionSnapshot _session;
        private IReviveOffer _reviveOffer;
        private ISessionHudPresenter _hud;
        private Action _zoneComplete;
        private int _lossZone;

        public SessionPresenter(ZoneCatalog zones, IWheelView wheel, IWheelSpinPresentation spinner,
            IZoneTransitionView zoneTransition, ILossPanelView lossPanel, IResultsPanelView results,
            IRewardPresentation rewards, IWheelTransition transition,
            IWheelVisualPresenter visuals, IRewardCatalog catalog, IRewardRowBuilder rows, IBombImpact bombImpact,
            ICurrencyHudView currencyHud)
        {
            _zones = zones;
            _wheel = wheel;
            _spinner = spinner;
            _zoneTransition = zoneTransition;
            _lossPanel = lossPanel;
            _results = results;
            _rewards = rewards;
            _transition = transition;
            _visuals = visuals;
            _catalog = catalog;
            _rows = rows;
            _bombImpact = bombImpact;
            _currencyHud = currencyHud;
            _wheelHome = wheel.Disc.Rect.anchoredPosition;
            // Cache delegates once so each zone transition does not allocate new ones.
            _populateIncoming = PopulateIncoming;
            _finishZoneTransition = FinishZoneTransition;
            _openLossPanel = OpenLossPanel;
        }

        public void Bind(ISessionSnapshot session, IReviveOffer reviveOffer, ISessionHudPresenter hud)
        {
            if (_session != null)
            {
                throw new InvalidOperationException("Session presenter is already bound.");
            }
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _reviveOffer = reviveOffer ?? throw new ArgumentNullException(nameof(reviveOffer));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
        }

        #endregion

        #region ISessionPresentation

        public void PlaySpin(int sliceIndex, ZoneWheel wheel, Action onComplete)
        {
            _spinner.SpinToSlice(sliceIndex, wheel.SliceCount, _wheel.Disc.Layout.StartAngle, onComplete);
        }

        public void PresentReward(RewardGrant grant, int sliceIndex, Action onComplete)
        {
            _hud.RefreshRewards();
            _rewards.Play(grant, _catalog.ResolveRequired(grant.RewardId), sliceIndex, onComplete);
        }

        /// <summary>Plays the bomb hit first; the loss panel and balances open when the impact hands off.</summary>
        public void ShowLoss(int zone, int bombSliceIndex)
        {
            _lossZone = zone;
            _bombImpact.Play(bombSliceIndex, _openLossPanel);
        }

        public void ShowResults(bool isMissionComplete)
        {
            _bombImpact.Cancel();
            _currencyHud.SetDeathScreenVisible(false);
            _lossPanel.HideImmediate();
            _results.Show(_rows.BuildRows(_session.RunRewards), isMissionComplete);
        }

        private void OpenLossPanel()
        {
            _lossPanel.ShowLoss(_zones.GetWheelForZone(_lossZone).BombSprite);
            _lossPanel.SetReviveOffer(_reviveOffer.ReviveCost, _reviveOffer.RevivesRemaining);
            _lossPanel.SetRecoverableRewards(_rows.BuildRows(_reviveOffer.RecoverableRewards));
            _currencyHud.SetDeathScreenVisible(true);
        }

        public void PlayZoneTransition(Action onComplete)
        {
            _zoneComplete = onComplete;
            _lossPanel.Hide();
            _transition.Play(_populateIncoming, _zoneTransition.PlayZoneTransition(_session.Zone, _zones), _finishZoneTransition);
        }

        public void Reset()
        {
            Cancel();
            ApplyZoneWheel();
            _lossPanel.HideImmediate();
            _results.Hide();
        }

        /// <summary>Stops every presentation and drops pending callbacks without advancing the session.</summary>
        public void Cancel()
        {
            _zoneComplete = null;
            _spinner.CancelSpin();
            _rewards.Cancel();
            _transition.Cancel();
            _bombImpact.Cancel();
            _currencyHud.SetDeathScreenVisible(false);
        }

        #endregion

        #region Wheel

        public void ApplyZoneWheel()
        {
            WheelDefinition definition = _zones.GetWheelForZone(_session.Zone);
            _wheel.Disc.Rect.anchoredPosition = _wheelHome;
            _wheel.SetIndicator(definition.IndicatorSprite);
            _visuals.Fill(_session.CurrentWheel, definition, _wheel.Disc);
        }

        private void PopulateIncoming(IWheelDisc incoming)
        {
            _visuals.Fill(_session.CurrentWheel, _zones.GetWheelForZone(_session.Zone), incoming);
        }

        private void FinishZoneTransition()
        {
            ApplyZoneWheel();
            Action completion = _zoneComplete;
            _zoneComplete = null;
            if (completion != null)
            {
                completion();
            }
        }

        #endregion
    }
}
