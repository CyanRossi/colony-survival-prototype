using System;

namespace ColonySurvival.Core
{
    /// <summary>
    /// Data loaded from population.json. Plain data holder, no engine references.
    /// [Serializable] here is System.Serializable, not tied to UnityEngine -
    /// Unity's JsonUtility can still populate it from the loading MonoBehaviour.
    /// </summary>
    [Serializable]
    public class PopulationConfig
    {
        public int villagerCount;
        public float startingFood;
        public float startingWater;
    }
}
