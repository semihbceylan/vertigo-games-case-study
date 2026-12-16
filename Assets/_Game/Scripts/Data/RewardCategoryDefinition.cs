using UnityEngine;

namespace Vertigo.WheelOfFortune.Data
{
    /// <summary>Display group for run rewards; lower sort orders are listed first.</summary>
    [CreateAssetMenu(menuName = "Wheel of Fortune/Reward Category", fileName = "RewardCategory_")]
    public sealed class RewardCategoryDefinition : ScriptableObject
    {
        #region Serialized Values

        [SerializeField] private string _displayName = "Category";
        [SerializeField, Min(0)] private int _sortOrder;

        #endregion

        #region Accessors

        public string DisplayName
        {
            get { return _displayName; }
        }

        public int SortOrder
        {
            get { return _sortOrder; }
        }

        #endregion
    }
}
