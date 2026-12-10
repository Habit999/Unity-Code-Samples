using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class FuelSpawner : MonoBehaviour
{
    [SerializeField] private GameObject fuelPrefab;
    [SerializeField] private Transform disableLine;
    [SerializeField] private float spawnRadius;
    [SerializeField] private float minSpawnTime;
    [SerializeField] private float maxSpawnTime;

    private float spawnTimer;

    private List<GameObject> fuelObjectPool;

    private void Awake()
    {
        fuelObjectPool = new List<GameObject>();
    }

    private void OnEnable()
    {
        VehicleManager.OnBroadcastSpeed += MoveFuel;
    }

    private void OnDisable()
    {
        VehicleManager.OnBroadcastSpeed -= MoveFuel;
    }

    private void Update()
    {
        SpawnTimer();
        CheckOutOfBounds();
    }

    private void MoveFuel(float speed)
    {
        foreach(var fuel in fuelObjectPool)
        {
            if (fuel.activeSelf)
            {
                Vector3 move = fuel.transform.position;
                move.z -= VehicleManager.Instance.Fuel > 0 ? speed : 0;
                fuel.transform.position = move;
            }
        }
    }

    private void SpawnTimer()
    {
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0)
        {
            SpawnFuel();
            spawnTimer = Random.Range(minSpawnTime, maxSpawnTime);
        }
    }

    private void SpawnFuel()
    {
        void RandomizeFuelAsset(GameObject target)
        {
            target.transform.rotation = Quaternion.Euler(target.transform.rotation.x, Random.Range(0f, 360f), target.transform.rotation.z);
            int randomChild = Random.Range(0, target.transform.childCount);
            for (int i = 0; i < target.transform.childCount; i++)
            {
                target.transform.GetChild(i).gameObject.SetActive(i == randomChild);
            }
        }

        Vector3 spawnPosition = transform.position + Random.insideUnitSphere * spawnRadius;
        spawnPosition.y = transform.position.y;
        foreach(var fuel in fuelObjectPool)
        {
            if (!fuel.activeSelf)
            {
                fuel.transform.position = spawnPosition;
                fuel.SetActive(true);
                RandomizeFuelAsset(fuel);
                return;
            }
        }

        // Spawn new fuel if no inactive fuel is available in the pool
        GameObject newFuel = Instantiate(fuelPrefab, transform);
        newFuel.transform.position = spawnPosition;
        RandomizeFuelAsset(newFuel);
        fuelObjectPool.Add(newFuel);
    }

    private void CheckOutOfBounds()
    {
        foreach(var fuel in fuelObjectPool)
        {
            if (fuel.activeSelf & fuel.transform.position.z <= disableLine.position.z)
            {
                fuel.SetActive(false);
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}