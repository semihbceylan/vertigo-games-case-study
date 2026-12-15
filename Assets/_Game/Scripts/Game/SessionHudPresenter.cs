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

        private readonly ISessionSnapshot _session;
        private readonly IEventBus _events;
        private readonly ZoneCatalog _zones;
        private readonly IZoneView _zoneView;
        private readonly IRunRewardsView _rewardsView;
        private readonly ILeaveButtonView _leaveButton;
        private readonly IButtonInteractability _spinButton;
        private readonly IRewardRowBuilder _rows;
        private bool _isSubscribed;

        public SessionHudPresenter(ISessionSnapshot session, IEventBus events, ZoneCatalog zones,
            IZoneView zoneView, IRunRewardsView rewardsView, ILeaveButtonView leaveButton,
            IButtonInteractability spinButton, IRewardRowBuilder rows)
        {
            _session = session;
            _events = events;
            _zones = zones;
            _zoneView = zoneView;
            _rewardsView = rewardsView;
            _leaveButton = leaveButton;
            _spinButton = spinButton;
            _rows = rows;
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
            _events.Subscribe<SessionChanged>(OnSessionChanged);
            _isSubscribed = true;
        }

        public void Unsubscribe()
        {
            if (!_isSubscribed)
            {
                return;
            }
            _events.Unsubscribe<SessionChanged>(OnSessionChanged);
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
            _rewardsView.SetRewards(_rows.BuildRows(_session.RunRewards));
        }

        #endregion
    }
}
