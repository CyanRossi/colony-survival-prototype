using NUnit.Framework;
using ColonySurvival.Core;

public class ColonySimulatorTests
{
    private static PopulationConfig Population(int villagers, float food, float water)
    {
        return new PopulationConfig
        {
            villagerCount = villagers,
            startingFood = food,
            startingWater = water
        };
    }

    private static ConsumptionConfig Consumption(float foodRate, float waterRate)
    {
        return new ConsumptionConfig
        {
            foodPerVillagerPerDay = foodRate,
            waterPerVillagerPerDay = waterRate
        };
    }

    [Test]
    public void AdvanceDay_DeductsVillagerCountTimesRate()
    {
        var sim = new ColonySimulator(
            Population(villagers: 10, food: 500f, water: 400f),
            Consumption(foodRate: 2f, waterRate: 3f));

        sim.AdvanceDay();

        // 10 villagers * 2 food/day = 20 deducted; 10 * 3 = 30 deducted
        Assert.AreEqual(480f, sim.FoodStored, 0.001f);
        Assert.AreEqual(370f, sim.WaterStored, 0.001f);
        Assert.AreEqual(1, sim.DayCount);
    }

    [Test]
    public void AdvanceDay_ClampsAtZero_AndTriggersStarving()
    {
        var sim = new ColonySimulator(
            Population(villagers: 5, food: 8f, water: 100f),
            Consumption(foodRate: 5f, waterRate: 1f));

        sim.AdvanceDay(); // needs 25 food, only has 8

        Assert.AreEqual(0f, sim.FoodStored, 0.001f);
        Assert.IsTrue(sim.IsStarving);
    }

    [Test]
    public void AdvanceDay_OnceStarving_StopsDeductingFurther()
    {
        var sim = new ColonySimulator(
            Population(villagers: 5, food: 8f, water: 100f),
            Consumption(foodRate: 5f, waterRate: 1f));

        sim.AdvanceDay(); // food hits 0, starving begins
        sim.AdvanceDay(); // second day should not push water below its normal deduction twice

        Assert.AreEqual(0f, sim.FoodStored, 0.001f);
        Assert.AreEqual(95f, sim.WaterStored, 0.001f); // takes day-1's normal deduction, then frozen
        Assert.AreEqual(2, sim.DayCount);
    }

    [Test]
    public void DaysRemaining_CalculatesFromCurrentReserveAndRate()
    {
        var sim = new ColonySimulator(
            Population(villagers: 4, food: 100f, water: 200f),
            Consumption(foodRate: 5f, waterRate: 2f));

        // Daily food = 4*5 = 20 -> 100/20 = 5 days
        Assert.AreEqual(5f, sim.FoodDaysRemaining, 0.001f);
        // Daily water = 4*2 = 8 -> 200/8 = 25 days
        Assert.AreEqual(25f, sim.WaterDaysRemaining, 0.001f);
    }
}
