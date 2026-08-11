using System.IO;
using UnityEngine;
using TMPro;
using ColonySurvival.Core;

/// <summary>
/// Unity-facing shell. Loads config JSON, ticks the accelerated clock
/// (1 real second = 1 game day), and pushes state to UI Text elements.
/// Contains no simulation math itself - all of that lives in ColonySimulator.
/// </summary>
public class ColonyManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI foodText;
    [SerializeField] private TextMeshProUGUI waterText;
    [SerializeField] private TextMeshProUGUI dayText;
    [SerializeField] private TextMeshProUGUI statusText;

    [Header("Config File Names (read from StreamingAssets)")]
    [SerializeField] private string populationFileName = "population.json";
    [SerializeField] private string consumptionFileName = "consumption.json";

    private ColonySimulator _simulator;
    private float _secondsSinceLastDay;
    private const float SecondsPerGameDay = 1f; // accelerated clock for the trial demo

    private void Start()
    {
        PopulationConfig population = LoadConfig<PopulationConfig>(populationFileName);
        ConsumptionConfig consumption = LoadConfig<ConsumptionConfig>(consumptionFileName);

        _simulator = new ColonySimulator(population, consumption);
        RefreshUI();
    }

    private void Update()
    {
        if (_simulator == null || _simulator.IsStarving) return;

        _secondsSinceLastDay += Time.deltaTime;
        if (_secondsSinceLastDay >= SecondsPerGameDay)
        {
            _secondsSinceLastDay -= SecondsPerGameDay;
            _simulator.AdvanceDay();
            RefreshUI();
        }
    }

    private void RefreshUI()
    {
        if (foodText != null)
            foodText.text = $"Food: {_simulator.FoodStored:F1}  ({FormatDays(_simulator.FoodDaysRemaining)} days left)";

        if (waterText != null)
            waterText.text = $"Water: {_simulator.WaterStored:F1}  ({FormatDays(_simulator.WaterDaysRemaining)} days left)";

        if (dayText != null)
            dayText.text = $"Day: {_simulator.DayCount}";

        if (statusText != null)
            statusText.text = _simulator.IsStarving ? "COLONY STARVING" : string.Empty;
    }

    private string FormatDays(float days)
    {
        return float.IsPositiveInfinity(days) ? "\u221E" : days.ToString("F1");
    }

    /// <summary>
    /// Reads a JSON file from StreamingAssets via File I/O. Works in the
    /// Editor and standalone builds. NOTE: on Android, StreamingAssets is
    /// inside the compressed APK/AAB, so File.ReadAllText will NOT work
    /// there - you'd need UnityWebRequest instead. Out of scope for this
    /// trial (Editor/desktop demo only) but worth flagging as a decision.
    /// </summary>
    private T LoadConfig<T>(string fileName) where T : class
    {
        string path = Path.Combine(Application.streamingAssetsPath, fileName);
        string json = File.ReadAllText(path);
        return JsonUtility.FromJson<T>(json);
    }
}
