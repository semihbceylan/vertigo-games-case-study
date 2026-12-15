using System.Text;
using UnityEngine;
using Vertigo.WheelOfFortune.Data;
using Vertigo.WheelOfFortune.UI;

namespace Vertigo.WheelOfFortune.Game
{
    /// <summary>Admin balance tools: grant Gold or Cash, empty Gold, reset both to their starting balances.</summary>
    [DisallowMultipleComponent]
    public sealed class AdminCurrencyCommands : AdminCommandGroup
    {
        #region Configuration

        [SerializeField] private UIButton _addGold;
        [SerializeField] private UIButton _addCash;
        [SerializeField] private UIButton _emptyGold;
        [SerializeField] private UIButton _resetBalances;
        [SerializeField] private CurrencyDefinition _gold;
        [SerializeField] private CurrencyDefinition _cash;
        [SerializeField, Min(1)] private long _grantAmount = 1000;

        #endregion

        #region Lifecycle

        private void OnEnable()
        {
            _addGold.Clicked += AddGold;
            _addCash.Clicked += AddCash;
            _emptyGold.Clicked += EmptyGold;
            _resetBalances.Clicked += ResetBalances;
        }

        private void OnDisable()
        {
            _addGold.Clicked -= AddGold;
            _addCash.Clicked -= AddCash;
            _emptyGold.Clicked -= EmptyGold;
            _resetBalances.Clicked -= ResetBalances;
        }

        #endregion

        #region Commands

        private void AddGold()
        {
            Grant(_gold);
        }

        private void AddCash()
        {
            Grant(_cash);
        }

        private void Grant(CurrencyDefinition currency)
        {
            if (Context != null)
            {
                Context.Wallet.Credit(currency.CurrencyId, _grantAmount);
            }
        }

        private void EmptyGold()
        {
            SetBalance(_gold, 0);
        }

        private void ResetBalances()
        {
            ResetToStarting(_gold);
            ResetToStarting(_cash);
        }

        private void ResetToStarting(CurrencyDefinition currency)
        {
            long starting;
            if (Context != null && Context.StartingBalances.TryGetValue(currency.CurrencyId, out starting))
            {
                SetBalance(currency, starting);
            }
        }

        /// <summary>Moves a balance with real wallet transactions, so persistence and events stay consistent.</summary>
        private void SetBalance(CurrencyDefinition currency, long target)
        {
            if (Context == null)
            {
                return;
            }
            long current = Context.Wallet.GetBalance(currency.CurrencyId);
            if (target > current)
            {
                Context.Wallet.Credit(currency.CurrencyId, target - current);
            }
            else if (target < current)
            {
                Context.Wallet.TrySpend(currency.CurrencyId, current - target);
            }
        }

        #endregion

        #region Panel Hooks

        public override void AppendStatus(StringBuilder text)
        {
            AppendBalance(text, _gold);
            text.Append("   ");
            AppendBalance(text, _cash);
            text.AppendLine();
        }

        private void AppendBalance(StringBuilder text, CurrencyDefinition currency)
        {
            text.Append(currency.DisplayName).Append(": ")
                .Append(RewardAmountFormatter.Format(Context.Wallet.GetBalance(currency.CurrencyId)));
        }

        #endregion

#if UNITY_EDITOR
        #region Editor Validation

        private void OnValidate()
        {
            if (!_addGold || !_addCash || !_emptyGold || !_resetBalances || !_gold || !_cash)
            {
                Debug.LogError("AdminCurrencyCommands has missing serialized references.", this);
            }
        }

        #endregion
#endif
    }
}
