using System;

namespace ColonySurvival.Core
{
    /// <summary>
    /// Data loaded from consumption.json.
    /// </summary>
    [Serializable]
    public class ConsumptionConfig
    {
        public float foodPerVillagerPerDay;
        public float waterPerVillagerPerDay;
    }
}
