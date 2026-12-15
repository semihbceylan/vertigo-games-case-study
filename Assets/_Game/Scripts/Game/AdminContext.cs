using System;
using System.Collections.Generic;
using Vertigo.WheelOfFortune.Core;
using Vertigo.WheelOfFortune.Data;

namespace Vertigo.WheelOfFortune.Game
{
    /// <summary>Session objects the admin commands act on.</summary>
    public sealed class AdminContext
    {
        private readonly Action _refresh;

        public AdminContext(GameSession session, ZoneCatalog zones, ForcedOutcomeRandom spinRandom,
            ICurrencyWallet wallet, IReadOnlyDictionary<string, long> startingBalances, Action refresh)
        {
            Session = session ?? throw new ArgumentNullException(nameof(session));
            Zones = zones ?? throw new ArgumentNullException(nameof(zones));
            SpinRandom = spinRandom ?? throw new ArgumentNullException(nameof(spinRandom));
            Wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            StartingBalances = startingBalances ?? throw new ArgumentNullException(nameof(startingBalances));
            _refresh = refresh ?? throw new ArgumentNullException(nameof(refresh));
        }

        public GameSession Session { get; }
        public ZoneCatalog Zones { get; }
        public ForcedOutcomeRandom SpinRandom { get; }
        public ICurrencyWallet Wallet { get; }
        public IReadOnlyDictionary<string, long> StartingBalances { get; }

        /// <summary>Asks the panel to redraw its buttons and status readout.</summary>
        public void RequestRefresh()
        {
            _refresh();
        }
    }
}
