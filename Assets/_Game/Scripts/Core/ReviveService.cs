using System;
using System.Collections.Generic;

namespace Vertigo.WheelOfFortune.Core
{
    /// <summary>
    /// Prices, pays for and restores revives within one run. A service built without a policy
    /// offers no revives.
    /// </summary>
    public sealed class ReviveService
    {
        #region Construction

        private readonly ICurrencyWallet _currencies;
        private readonly RevivePolicy _policy;
        private readonly RewardWallet _clearedRewards = new RewardWallet();
        private int _revivesUsed;

        public ReviveService()
        {
        }

        public ReviveService(ICurrencyWallet currencies, RevivePolicy policy)
        {
            _currencies = currencies ?? throw new ArgumentNullException(nameof(currencies));
            _policy = policy ?? throw new ArgumentNullException(nameof(policy));
        }

        #endregion

        #region Queries

        public IReadOnlyDictionary<string, long> ClearedRewards
        {
            get { return _clearedRewards.Totals; }
        }

        public int RevivesRemaining
        {
            get { return _policy == null ? 0 : _policy.MaxRevives - _revivesUsed; }
        }

        public bool IsAvailable
        {
            get { return RevivesRemaining > 0; }
        }

        public long GetCost(int zone)
        {
            return _policy == null ? 0 : _policy.GetCost(zone);
        }

        #endregion

        #region Commands

        /// <summary>Keeps the rewards a bomb is about to clear, so a revive can restore them.</summary>
        public void RecordClearedRewards(RewardWallet wallet)
        {
            _clearedRewards.Clear();
            foreach (RewardGrant grant in wallet.Grants)
            {
                _clearedRewards.Add(grant);
            }
        }

        /// <summary>
        /// Spends the zone's revive cost and restores the cleared rewards into the run wallet.
        /// Returns false, changing nothing, when no revive is left or the balance is too low.
        /// </summary>
        public bool TryRevive(int zone, RewardWallet wallet)
        {
            if (!IsAvailable || !_currencies.TrySpend(_policy.CurrencyId, GetCost(zone)))
            {
                return false;
            }
            _revivesUsed++;
            foreach (RewardGrant grant in _clearedRewards.Grants)
            {
                wallet.Add(grant);
            }
            _clearedRewards.Clear();
            return true;
        }

        public void ResetRun()
        {
            _revivesUsed = 0;
            _clearedRewards.Clear();
        }

        #endregion
    }
}
