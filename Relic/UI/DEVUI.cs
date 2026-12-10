using TMPro;
using UnityEngine;

public class DEVUI : MonoBehaviour
{
    [SerializeField] private GameObject devUI;
    [SerializeField] private TextMeshProUGUI vehicleFuelText;
    [SerializeField] private TextMeshProUGUI suspensionIntegrityText;
    [SerializeField] private TextMeshProUGUI demonDistanceText;
    [SerializeField] private TextMeshProUGUI destinationDistanceText;

    private bool isDevUIEnabled = false;

    private void Awake()
    {
        DisableDevUI();
    }

    private void OnEnable()
    {
        VehicleManager.OnFuelChanged += UpdateVehicleFuel;
        HydraulicSystem.OnIntegrityChange += UpdateHydraulicIntegrity;
        DemonManager.OnDemonDistanceChanged += UpdateDemonDistance;
        ProgressionManager.OnProgressionChanged += UpdateDestinationDistance;
    }

    private void OnDisable()
    {
        VehicleManager.OnFuelChanged -= UpdateVehicleFuel;
        HydraulicSystem.OnIntegrityChange -= UpdateHydraulicIntegrity;
        DemonManager.OnDemonDistanceChanged -= UpdateDemonDistance;
        ProgressionManager.OnProgressionChanged -= UpdateDestinationDistance;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            isDevUIEnabled = !isDevUIEnabled;
            if (isDevUIEnabled)
            {
                EnableDevUI();
            }
            else
            {
                DisableDevUI();
            }
        }
    }

    private void EnableDevUI()
    {
        devUI.SetActive(true);
    }

    private void DisableDevUI()
    {
        devUI.SetActive(false);
    }

    private void UpdateVehicleFuel(float fuel)
    {
        vehicleFuelText.text = $"Vehicle Fuel: {fuel:F2}%";
    }

    private void UpdateHydraulicIntegrity(float integrity)
    {
        suspensionIntegrityText.text = $"Hydraulic Integrity: {integrity:F0}%";
    }

    private void UpdateDemonDistance(float distance)
    {
        demonDistanceText.text = $"Demon Distance: {distance:F0}m";
    }

    private void UpdateDestinationDistance(float distance)
    {
        destinationDistanceText.text = $"Destination Distance: {distance:F0}m";
    }
}
