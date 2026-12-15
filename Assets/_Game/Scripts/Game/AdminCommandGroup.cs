using System.Text;
using UnityEngine;

namespace Vertigo.WheelOfFortune.Game
{
    /// <summary>One group of admin panel buttons. The panel binds, refreshes and reads every group.</summary>
    public abstract class AdminCommandGroup : MonoBehaviour
    {
        #region Binding

        protected AdminContext Context { get; private set; }

        public void Bind(AdminContext context)
        {
            Context = context;
        }

        #endregion

        #region Panel Hooks

        public virtual void OnSessionChanged()
        {
        }

        /// <summary>Updates button availability; <paramref name="isReady"/> when the session accepts a spin.</summary>
        public virtual void Refresh(bool isReady)
        {
        }

        public virtual void AppendStatus(StringBuilder text)
        {
        }

        #endregion
    }
}
