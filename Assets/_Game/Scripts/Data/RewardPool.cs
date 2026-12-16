using System;
using UnityEngine;

namespace Vertigo.WheelOfFortune.Data
{
    [Serializable]
    public struct RewardPoolItem
    {
        public RewardDefinition Reward;
        [Min(0f)] public float Weight;
    }

    /// <summary>Weighted rewards a wheel draws its slices from.</summary>
    [CreateAssetMenu(menuName = "Wheel of Fortune/Reward Pool", fileName = "Pool_")]
    public sealed class RewardPool : ScriptableObject
    {
        #region Serialized Values

        [SerializeField] private RewardPoolItem[] _entries = new RewardPoolItem[0];

        #endregion

        #region Accessors

        public RewardPoolItem[] Entries
        {
            get { return _entries; }
        }

        #endregion

#if UNITY_EDITOR
        #region Validation

        private void OnValidate()
        {
            foreach (RewardPoolItem entry in _entries)
            {
                if (!entry.Reward)
                {
                    Debug.LogError("Reward pool contains an empty entry: " + name, this);
                }
            }
        }

        #endregion
#endif
    }
}
