using Vertigo.WheelOfFortune.Core;
using Vertigo.WheelOfFortune.Data;
using Vertigo.WheelOfFortune.UI;

namespace Vertigo.WheelOfFortune.Game
{
    public interface ISessionHudPresenter
    {
        void Refresh();
        void RefreshRewards();
    }

    /// <summary>
    /// Projects the session's state-object capabilities into HUD widgets whenever the session
    /// publishes <see cref="SessionChanged"/>. It never changes session flow.
    /// </summary>
    public sealed class SessionHudPresenter : ISessionHudPresenter
    {
        #region Construction

        private readonly GameSession _session;
        private readonly ZoneCatalog _zones;
        private readonly IZoneView _zoneView;
        private readonly IRunRewardsView _rewardsView;
        private readonly ILeaveButtonView _leaveButton;
        private readonly IButtonInteractability _spinButton;
        private readonly RewardCatalogPresenter _catalog;
        private bool _isSubscribed;

        public SessionHudPresenter(GameSession session, ZoneCatalog zones, IZoneView zoneView,
            IRunRewardsView rewardsView, ILeaveButtonView leaveButton, IButtonInteractability spinButton,
            RewardCatalogPresenter catalog)
        {
            _session = session;
            _zones = zones;
            _zoneView = zoneView;
            _rewardsView = rewardsView;
            _leaveButton = leaveButton;
            _spinButton = spinButton;
            _catalog = catalog;
        }

        #endregion

        #region Subscription

        /// <summary>Idempotent so repeated enable cycles never register a second listener.</summary>
        public void Subscribe()
        {
            if (_isSubscribed)
            {
                return;
            }
            _session.Events.Subscribe<SessionChanged>(OnSessionChanged);
            _isSubscribed = true;
        }

        public void Unsubscribe()
        {
            if (!_isSubscribed)
            {
                return;
            }
            _session.Events.Unsubscribe<SessionChanged>(OnSessionChanged);
            _isSubscribed = false;
        }

        private void OnSessionChanged(SessionChanged message)
        {
            Refresh();
        }

        #endregion

        #region Projection

        public void Refresh()
        {
            if (_session.IsZoneTransitioning)
            {
                _zoneView.SetZoneMaps(_session.Zone, _zones);
            }
            else
            {
                _zoneView.SetZone(_session.Zone, _zones);
            }
            _leaveButton.SetLeaveAvailable(_session.IsLeaveAllowed);
            _spinButton.IsInteractable = _session.IsSpinAllowed;
            _leaveButton.SetLeaveVisible(!_session.IsRestartAllowed);
            RefreshRewards();
        }

        public void RefreshRewards()
        {
            _rewardsView.SetRewards(_catalog.BuildRows(_session.Wallet));
        }

        #endregion
    }
}
