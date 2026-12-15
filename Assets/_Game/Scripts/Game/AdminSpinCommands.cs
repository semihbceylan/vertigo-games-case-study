using System.Text;
using UnityEngine;
using Vertigo.WheelOfFortune.Core;
using Vertigo.WheelOfFortune.UI;

namespace Vertigo.WheelOfFortune.Game
{
    /// <summary>Admin next-spin control: pick a slot, or the bomb, for the next spin to land on.</summary>
    [DisallowMultipleComponent]
    public sealed class AdminSpinCommands : AdminCommandGroup
    {
        #region Configuration

        private const int NO_SLOT = -1;
        private const int FIRST_SLOT = 0;

        [SerializeField] private UIButton _slotPrevious;
        [SerializeField] private UIButton _slotNext;
        [SerializeField] private UIButton _forceSlot;
        [SerializeField] private UIButton _forceBomb;

        private ZoneWheel _forcedWheel;
        private int _selectedSlot;

        #endregion

        #region Lifecycle

        private void OnEnable()
        {
            _slotPrevious.Clicked += SelectPreviousSlot;
            _slotNext.Clicked += SelectNextSlot;
            _forceSlot.Clicked += ForceSelectedSlot;
            _forceBomb.Clicked += ForceBomb;
        }

        private void OnDisable()
        {
            _slotPrevious.Clicked -= SelectPreviousSlot;
            _slotNext.Clicked -= SelectNextSlot;
            _forceSlot.Clicked -= ForceSelectedSlot;
            _forceBomb.Clicked -= ForceBomb;
        }

        #endregion

        #region Commands

        private void SelectPreviousSlot()
        {
            StepSlot(-1);
        }

        private void SelectNextSlot()
        {
            StepSlot(1);
        }

        private void StepSlot(int delta)
        {
            if (Context == null)
            {
                return;
            }
            int count = Context.Session.CurrentWheel.SliceCount;
            _selectedSlot = ((_selectedSlot + delta) % count + count) % count;
            Context.RequestRefresh();
        }

        private void ForceSelectedSlot()
        {
            Force(_selectedSlot);
        }

        private void ForceBomb()
        {
            int bomb = FindBombSlot();
            if (bomb != NO_SLOT)
            {
                Force(bomb);
            }
        }

        private void Force(int slot)
        {
            if (Context == null)
            {
                return;
            }
            Context.SpinRandom.Force(slot);
            _forcedWheel = Context.Session.CurrentWheel;
            Context.RequestRefresh();
        }

        private int FindBombSlot()
        {
            if (Context == null)
            {
                return NO_SLOT;
            }
            ZoneWheel wheel = Context.Session.CurrentWheel;
            for (int i = FIRST_SLOT; i < wheel.SliceCount; i++)
            {
                if (wheel[i].IsBomb)
                {
                    return i;
                }
            }
            return NO_SLOT;
        }

        #endregion

        #region Panel Hooks

        public override void OnSessionChanged()
        {
            // A forced slot belongs to the wheel it was chosen on; drop it if the wheel was replaced.
            if (Context.SpinRandom.HasForcedOutcome && Context.Session.CurrentWheel != _forcedWheel)
            {
                Context.SpinRandom.ClearForced();
            }
            if (_selectedSlot >= Context.Session.CurrentWheel.SliceCount)
            {
                _selectedSlot = FIRST_SLOT;
            }
        }

        public override void Refresh(bool isReady)
        {
            _forceSlot.IsInteractable = isReady;
            _forceBomb.IsInteractable = isReady && FindBombSlot() != NO_SLOT;
        }

        public override void AppendStatus(StringBuilder text)
        {
            ZoneWheel wheel = Context.Session.CurrentWheel;
            WheelSlice selected = wheel[_selectedSlot];
            text.Append("Slot ").Append(_selectedSlot + 1).Append('/').Append(wheel.SliceCount).Append(": ")
                .Append(selected.IsBomb ? "BOMB" : selected.Reward.RewardId + " x" + RewardAmountFormatter.Format(selected.Reward.Amount))
                .AppendLine();
            text.Append("Next spin: ");
            if (Context.SpinRandom.HasForcedOutcome)
            {
                text.Append("forced to slot ").Append(Context.SpinRandom.ForcedOutcome + 1);
            }
            else
            {
                text.Append("random");
            }
            text.AppendLine();
        }

        #endregion

#if UNITY_EDITOR
        #region Editor Validation

        private void OnValidate()
        {
            if (!_slotPrevious || !_slotNext || !_forceSlot || !_forceBomb)
            {
                Debug.LogError("AdminSpinCommands has missing serialized references.", this);
            }
        }

        #endregion
#endif
    }
}
