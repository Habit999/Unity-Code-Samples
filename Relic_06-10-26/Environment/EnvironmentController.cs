using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class EnvironmentController : MonoBehaviour
{
    [SerializeField] private GameObject groundPrefab;
    [SerializeField] private float distanceBetweenTerrainObjects = 180;
    [SerializeField] private float spawnNewTerrainTravelDistance;
    [SerializeField] private float disableTerrainDistance;

    private List<GameObject> groundObjectPool;

    private Transform lastSpawnedGroundObject;

    private void Awake()
    {
        SpawnNewTerrain();
    }

    private void Start()
    {
        VehicleManager.OnBroadcastSpeed += MoveGround;
    }

    private void OnDisable()
    {
        VehicleManager.OnBroadcastSpeed -= MoveGround;
    }

    private void Update()
    {
        SpawnNewTerrain();
        CheckDisableDistance();
    }

    private void MoveGround(float speed)
    {
        foreach (var groundObject in groundObjectPool)
        {
            if (groundObject.activeSelf)
            {
                Vector3 move = groundObject.transform.position;
                move.z -= speed;
                groundObject.transform.position = move;
            }
        }
    }

    private void SpawnNewTerrain()
    {
        if(groundObjectPool == null)
        {
            groundObjectPool = new List<GameObject>();
            GameObject newFloor = Instantiate(groundPrefab, new Vector3(0, 0, 0), Quaternion.identity, transform);
            groundObjectPool.Add(newFloor);
            lastSpawnedGroundObject = newFloor.transform;
        }
        else
        {
            if (lastSpawnedGroundObject.position.z < -spawnNewTerrainTravelDistance)
            {
                float newZPosition = lastSpawnedGroundObject.position.z + distanceBetweenTerrainObjects;
                foreach (var groundObject in groundObjectPool)
                {
                    if(!groundObject.activeSelf)
                    {
                        groundObject.transform.position = new Vector3(0, 0, newZPosition);
                        groundObject.SetActive(true);
                        lastSpawnedGroundObject = groundObject.transform;
                        return;
                    }
                    else
                    {
                        GameObject newFloor = Instantiate(groundPrefab, new Vector3(transform.position.x, 0, newZPosition), Quaternion.identity, transform);
                        groundObjectPool.Add(newFloor);
                        lastSpawnedGroundObject = newFloor.transform;
                        return;
                    }
                }
            }
        }
    }

    private void CheckDisableDistance()
    {
        foreach(var floorObject in groundObjectPool)
        {
            if (floorObject.activeSelf && floorObject.transform.position.z < disableTerrainDistance)
            {
                floorObject.SetActive(false);
            }
        }
    }

#if UNITY_EDITOR

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position + new Vector3(0, 0, -spawnNewTerrainTravelDistance), new Vector3(2, 1, 0.5f));
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position + new Vector3(0, 0, disableTerrainDistance), new Vector3(2, 1, 0.5f));
    }

#endif
}
