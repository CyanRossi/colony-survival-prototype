using System;

namespace ColonySurvival.Core
{
    /// <summary>
    /// Pure C# simulation of colony food/water depletion over game days.
    /// No UnityEngine references, no MonoBehaviour inheritance - can be
    /// unit tested and reasoned about with zero dependency on the engine.
    /// </summary>
    public class ColonySimulator
    {
        private readonly int _villagerCount;
        private readonly float _foodPerVillagerPerDay;
        private readonly float _waterPerVillagerPerDay;

        public float FoodStored { get; private set; }
        public float WaterStored { get; private set; }
        public int DayCount { get; private set; }

        public bool IsStarving => FoodStored <= 0f || WaterStored <= 0f;

        public float DailyFoodConsumption => _villagerCount * _foodPerVillagerPerDay;
        public float DailyWaterConsumption => _villagerCount * _waterPerVillagerPerDay;

        public float FoodDaysRemaining => GetDaysRemaining(FoodStored, DailyFoodConsumption);
        public float WaterDaysRemaining => GetDaysRemaining(WaterStored, DailyWaterConsumption);

        public ColonySimulator(PopulationConfig population, ConsumptionConfig consumption)
        {
            if (population == null) throw new ArgumentNullException(nameof(population));
            if (consumption == null) throw new ArgumentNullException(nameof(consumption));

            _villagerCount = population.villagerCount;
            _foodPerVillagerPerDay = consumption.foodPerVillagerPerDay;
            _waterPerVillagerPerDay = consumption.waterPerVillagerPerDay;

            FoodStored = population.startingFood;
            WaterStored = population.startingWater;
            DayCount = 0;
        }

        /// <summary>
        /// Advances the simulation by exactly one game day, deducting
        /// villagerCount * consumptionRate from each reserve. Reserves
        /// are clamped at zero and never go negative.
        /// </summary>
        public void AdvanceDay()
        {
            if (IsStarving)
            {
                // Already out of a resource - the day still passes,
                // but there's nothing left to deduct.
                DayCount++;
                return;
            }

            FoodStored = Math.Max(0f, FoodStored - DailyFoodConsumption);
            WaterStored = Math.Max(0f, WaterStored - DailyWaterConsumption);
            DayCount++;
        }

        /// <summary>
        /// Days remaining for a reserve at its current daily consumption rate.
        /// Returns positive infinity if there is no consumption (avoids /0).
        /// </summary>
        public float GetDaysRemaining(float stored, float dailyRate)
        {
            if (dailyRate <= 0f) return float.PositiveInfinity;
            return stored / dailyRate;
        }
    }
}
