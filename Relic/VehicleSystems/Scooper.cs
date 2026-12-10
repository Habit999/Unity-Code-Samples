using UnityEngine;

public class Scooper : MonoBehaviour
{
    [SerializeField] private float minFuelCollected;
    [SerializeField] private float maxFuelCollected;

    private void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Fuel"))
        {
            col.gameObject.SetActive(false);
            float fuelAmount = Random.Range(minFuelCollected, maxFuelCollected);
            VehicleManager.Instance.AddFuel(fuelAmount);
            print("Collected " + fuelAmount + " fuel!");
        }
    }
}
