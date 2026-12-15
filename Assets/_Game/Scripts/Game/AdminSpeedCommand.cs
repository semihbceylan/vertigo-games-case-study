using DG.Tweening;
using TMPro;
using UnityEngine;
using Vertigo.WheelOfFortune.UI;

namespace Vertigo.WheelOfFortune.Game
{
    /// <summary>Admin animation speed: cycles the DOTween time scale and restores it when disabled.</summary>
    [DisallowMultipleComponent]
    public sealed class AdminSpeedCommand : AdminCommandGroup
    {
        #region Configuration

        private const string SPEED_FORMAT = "Speed {0}x";

        [SerializeField] private UIButton _speed;
        [SerializeField] private TMP_Text _speedLabel;
        [Tooltip("Animation speeds the speed button cycles through, starting with the first; applied to every DOTween tween.")]
        [SerializeField, Min(0.01f)] private float[] _timeScales = { 1f, 2f, 0.5f, 0.25f };

        private int _speedIndex;
        private float _restoreTimeScale;

        #endregion

        #region Lifecycle

        private void Awake()
        {
            _restoreTimeScale = DOTween.timeScale;
        }

        private void OnEnable()
        {
            _speed.Clicked += CycleSpeed;
            ShowSpeed();
        }

        private void OnDisable()
        {
            _speed.Clicked -= CycleSpeed;
            RestoreSpeed();
        }

        private void OnDestroy()
        {
            RestoreSpeed();
        }

        #endregion

        #region Commands

        private void CycleSpeed()
        {
            _speedIndex = (_speedIndex + 1) % _timeScales.Length;
            DOTween.timeScale = _timeScales[_speedIndex];
            ShowSpeed();
        }

        private void RestoreSpeed()
        {
            if (_speedIndex == 0 && Mathf.Approximately(DOTween.timeScale, _restoreTimeScale))
            {
                return;
            }
            _speedIndex = 0;
            DOTween.timeScale = _restoreTimeScale;
        }

        private void ShowSpeed()
        {
            _speedLabel.text = string.Format(SPEED_FORMAT, _timeScales[_speedIndex]);
        }

        #endregion

#if UNITY_EDITOR
        #region Editor Validation

        private void OnValidate()
        {
            if (!_speed || !_speedLabel)
            {
                Debug.LogError("AdminSpeedCommand has missing serialized references.", this);
            }
            if (_timeScales == null || _timeScales.Length == 0)
            {
                Debug.LogError("AdminSpeedCommand needs at least one animation speed.", this);
                return;
            }
            foreach (float scale in _timeScales)
            {
                if (scale <= 0f)
                {
                    Debug.LogError("AdminSpeedCommand animation speeds must be positive.", this);
                }
            }
        }

        #endregion
#endif
    }
}
