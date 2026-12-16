using TMPro;
using UnityEngine;

namespace Vertigo.WheelOfFortune.UI
{
    /// <summary>Shows the build version so screenshots and recordings identify the APK they came from.</summary>
    public sealed class VersionLabel : MonoBehaviour
    {
        #region Serialized References

        [SerializeField] private TMP_Text _label;
        [Tooltip("Composite format; {0} is the application version from Player Settings.")]
        [SerializeField] private string _format = "v{0}";

        #endregion

        #region Unity Lifecycle

        private void Awake()
        {
            _label.text = string.Format(_format, Application.version);
        }

        #endregion

#if UNITY_EDITOR
        #region Editor Wiring

        private void OnValidate()
        {
            if (!_label)
            {
                _label = GetComponent<TMP_Text>();
            }
        }

        #endregion
#endif
    }
}
