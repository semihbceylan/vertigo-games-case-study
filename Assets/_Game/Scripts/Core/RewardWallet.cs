using System.Collections.Generic;

namespace Vertigo.WheelOfFortune.Core
{
    /// <summary>Rewards collected in the current run; a bomb clears them.</summary>
    public sealed class RewardWallet
    {
        #region Run Rewards

        private readonly List<RewardGrant> _grants = new List<RewardGrant>();
        private readonly Dictionary<string, long> _totals = new Dictionary<string, long>();


        public IReadOnlyList<RewardGrant> Grants { get { return _grants; } }
        public IReadOnlyDictionary<string, long> Totals { get { return _totals; } }
        public int Count { get { return _grants.Count; } }
        public bool IsEmpty { get { return _grants.Count == 0; } }

        public void Add(RewardGrant grant)
        {
            _grants.Add(grant);

            long current;
            _totals.TryGetValue(grant.RewardId, out current);
            _totals[grant.RewardId] = current + grant.Amount;
        }

        public void Clear()
        {
            if (_grants.Count == 0)
            {
                return;
            }

            _grants.Clear();
            _totals.Clear();
        }

        #endregion
    }
}
