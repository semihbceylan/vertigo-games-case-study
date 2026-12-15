using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using Vertigo.WheelOfFortune.Core;
using Vertigo.WheelOfFortune.Data;

namespace Vertigo.WheelOfFortune.UI
{
    #region Input Sources

    /// <summary>Local click notification raised by a button wrapper.</summary>
    public interface IClickSource
    {
        event UnityAction Clicked;
    }

    public interface IButtonInteractability
    {
        bool IsInteractable { get; set; }
    }

    /// <summary>Loss panel commands requested by the player.</summary>
    public interface ILossPanelInput
    {
        event Action RestartRequested;
        event Action ReviveRequested;
        void ShowInsufficientFunds();
    }

    public interface IResultsInput
    {
        event Action RestartRequested;
    }

    #endregion

    #region Session Projection

    /// <summary>Zone strip and side zone maps.</summary>
    public interface IZoneView
    {
        void SetZone(int zone, ZoneCatalog zones);
        void SetZoneMaps(int zone, ZoneCatalog zones);
    }

    /// <summary>Zone strip animation between zones.</summary>
    public interface IZoneTransitionView
    {
        Sequence PlayZoneTransition(int zone, ZoneCatalog zones);
    }

    /// <summary>Rewards collected in the current run.</summary>
    public interface IRunRewardsView
    {
        void SetRewards(IReadOnlyList<RewardRowData> rows);
    }

    public interface ILeaveButtonView
    {
        void SetLeaveAvailable(bool isAvailable);
        void SetLeaveVisible(bool isVisible);
    }

    /// <summary>Loss panel: the bomb, the revive offer and the rewards a revive restores.</summary>
    public interface ILossPanelView
    {
        void ShowLoss(Sprite bombIcon);
        void SetReviveOffer(long cost, int remaining);
        void SetRecoverableRewards(IReadOnlyList<RewardRowData> rows);
        void Hide();
        void HideImmediate();
    }

    public interface IResultsPanelView
    {
        void Show(IReadOnlyList<RewardRowData> rows, bool isMissionComplete);
        void Hide();
    }

    /// <summary>Persistent balance HUD shown with the loss panel.</summary>
    public interface ICurrencyHudView
    {
        void Bind(ICurrencyWallet wallet, IEventBus events);
        void SetDeathScreenVisible(bool isVisible);
    }

    #endregion

    #region Reward Presentation

    public interface IRewardShowcase
    {
        event Action Dismissed;
        void Show(Sprite icon, string label, long amount);
        void HideImmediate();
    }

    /// <summary>Destinations for flown reward icons.</summary>
    public interface IRewardRowTargets
    {
        RectTransform ListRect { get; }
        bool TryGetRowIcon(string id, out RectTransform icon);
        void PunchRow(string id);
    }

    #endregion
}
