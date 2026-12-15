using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using Vertigo.WheelOfFortune.Core;
using Vertigo.WheelOfFortune.Data;
using Vertigo.WheelOfFortune.UI;

namespace Vertigo.WheelOfFortune.Game
{
    /// <summary>
    /// Hidden debug panel for the editor and development builds; it deactivates itself in release
    /// builds. Opens after quick taps on an invisible corner button. Hosts the admin command groups
    /// and the status readout; every command goes through the public session and wallet APIs.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AdminPanel : MonoBehaviour
    {
        #region Configuration

        private const float SHOWN_ALPHA = 1f;
        private const float HIDDEN_ALPHA = 0f;

        [SerializeField] private CanvasGroup _window;
        [SerializeField] private UIButton _trigger;
        [SerializeField] private UIButton _close;
        [SerializeField] private TMP_Text _status;
        [Tooltip("Command groups in status readout order.")]
        [SerializeField] private AdminCommandGroup[] _commands = new AdminCommandGroup[0];

        [Header("Hidden trigger")]
        [SerializeField, Min(2)] private int _requiredTaps = 4;
        [Tooltip("All taps must land within this many seconds.")]
        [SerializeField, Min(0.1f)] private float _tapWindow = 1.5f;

        #endregion

        #region Runtime State

        private readonly StringBuilder _text = new StringBuilder();
        private GameSession _session;
        private float _firstTapTime;
        private int _tapCount;
        private bool _isOpen;
        private bool _isSubscribed;

        #endregion

        #region Lifecycle

        private void Awake()
        {
            if (!Debug.isDebugBuild)
            {
                // Release builds never expose the panel or its hidden trigger.
                gameObject.SetActive(false);
                return;
            }
            SetOpen(false);
        }

        private void OnEnable()
        {
            _trigger.Clicked += OnTriggerTapped;
            _close.Clicked += Close;
            Subscribe();
        }

        private void OnDisable()
        {
            _trigger.Clicked -= OnTriggerTapped;
            _close.Clicked -= Close;
            Unsubscribe();
        }

        /// <summary>Supplied by the composition root in editor and development builds only.</summary>
        public void Bind(GameSession session, ZoneCatalog zones, ForcedOutcomeRandom spinRandom,
            ICurrencyWallet wallet, IReadOnlyDictionary<string, long> startingBalances)
        {
            Unsubscribe();
            _session = session;
            var context = new AdminContext(session, zones, spinRandom, wallet, startingBalances, Refresh);
            foreach (AdminCommandGroup command in _commands)
            {
                command.Bind(context);
            }
            if (isActiveAndEnabled)
            {
                Subscribe();
            }
            Refresh();
        }

        private void Subscribe()
        {
            if (_isSubscribed || _session == null)
            {
                return;
            }
            _session.Events.Subscribe<SessionChanged>(OnSessionChanged);
            _session.Events.Subscribe<CurrencyBalanceChanged>(OnBalanceChanged);
            _isSubscribed = true;
        }

        private void Unsubscribe()
        {
            if (!_isSubscribed)
            {
                return;
            }
            _session.Events.Unsubscribe<SessionChanged>(OnSessionChanged);
            _session.Events.Unsubscribe<CurrencyBalanceChanged>(OnBalanceChanged);
            _isSubscribed = false;
        }

        #endregion

        #region Hidden Trigger

        private void OnTriggerTapped()
        {
            float now = Time.unscaledTime;
            if (_tapCount == 0 || now - _firstTapTime > _tapWindow)
            {
                _firstTapTime = now;
                _tapCount = 0;
            }
            _tapCount++;
            if (_tapCount < _requiredTaps)
            {
                return;
            }
            _tapCount = 0;
            SetOpen(!_isOpen);
        }

        private void Close()
        {
            SetOpen(false);
        }

        private void SetOpen(bool isOpen)
        {
            _isOpen = isOpen;
            _window.alpha = isOpen ? SHOWN_ALPHA : HIDDEN_ALPHA;
            _window.interactable = isOpen;
            _window.blocksRaycasts = isOpen;
            if (isOpen)
            {
                Refresh();
            }
        }

        #endregion

        #region Readout

        private void OnSessionChanged(SessionChanged message)
        {
            foreach (AdminCommandGroup command in _commands)
            {
                command.OnSessionChanged();
            }
            Refresh();
        }

        private void OnBalanceChanged(CurrencyBalanceChanged message)
        {
            Refresh();
        }

        private void Refresh()
        {
            if (_session == null || !_isOpen)
            {
                return;
            }
            bool isReady = _session.IsSpinAllowed;
            _text.Length = 0;
            _text.Append("State: ").Append(_session.StateName).AppendLine();
            _text.Append("Zone ").Append(_session.Zone).Append(" (").Append(_session.CurrentZoneKind.Id).Append(')').AppendLine();
            _text.Append("Revives left: ").Append(_session.RevivesRemaining)
                .Append("   Revive cost: ").Append(RewardAmountFormatter.Format(_session.ReviveCost)).AppendLine();
            foreach (AdminCommandGroup command in _commands)
            {
                command.Refresh(isReady);
                command.AppendStatus(_text);
            }
            while (_text.Length > 0 && char.IsWhiteSpace(_text[_text.Length - 1]))
            {
                _text.Length--;
            }
            _status.text = _text.ToString();
        }

        #endregion

#if UNITY_EDITOR
        #region Editor Validation

        private void OnValidate()
        {
            if (!_window || !_trigger || !_close || !_status)
            {
                Debug.LogError("AdminPanel has missing serialized references.", this);
            }
            foreach (AdminCommandGroup command in _commands)
            {
                if (!command)
                {
                    Debug.LogError("AdminPanel has an empty command group entry.", this);
                }
            }
        }

        #endregion
#endif
    }
}
