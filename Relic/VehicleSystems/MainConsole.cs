using TMPro;
using UnityEngine;

public class MainConsole : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI outpostDistanceText;
    [SerializeField] private TextMeshProUGUI fuelAmountText;
    [SerializeField] private TextMeshProUGUI hydraulicIntegrityText;

    private void OnEnable()
    {
        ProgressionManager.OnProgressionChanged += UpdateOutpostDistance;
        VehicleManager.OnFuelChanged += UpdateFuelAmount;
        HydraulicSystem.OnIntegrityChange += UpdateHydraulicIntegrity;
    }

    private void OnDisable()
    {
        ProgressionManager.OnProgressionChanged -= UpdateOutpostDistance;
        VehicleManager.OnFuelChanged -= UpdateFuelAmount;
        HydraulicSystem.OnIntegrityChange -= UpdateHydraulicIntegrity;
    }

    private void UpdateOutpostDistance(float distance)
    {
        outpostDistanceText.text = $"{distance:F0}m";
    }

    private void UpdateFuelAmount(float fuelAmount)
    {
        fuelAmountText.text = $"{fuelAmount:F0}%";
    }

    private void UpdateHydraulicIntegrity(float integrity)
    {
        hydraulicIntegrityText.text = $"{integrity:F0}%";
    }
}
