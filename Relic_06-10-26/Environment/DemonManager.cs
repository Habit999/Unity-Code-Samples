using System;
using UnityEngine;

public class DemonManager : MonoBehaviour
{
    public static event Action<float> OnDemonDistanceChanged;

    [SerializeField] private float demonApproachSpeed;
    [SerializeField] private float demonStartDistance;
    private float demonDistance;

    private void Start()
    {
        demonDistance = demonStartDistance;
        VehicleManager.OnBroadcastSpeed += RegressDemonApproach;
    }

    private void OnDisable()
    {
        VehicleManager.OnBroadcastSpeed -= RegressDemonApproach;
    }

    private void Update()
    {
        ProgressDemonApproach();
    }

    private void ProgressDemonApproach()
    {
        demonDistance -= demonApproachSpeed * Time.deltaTime;
        OnDemonDistanceChanged?.Invoke(demonDistance);

        if(demonDistance <= 0)
        {
            DemonKill();
        }
    }

    private void RegressDemonApproach(float vehicleSpeed)
    {
        demonDistance += vehicleSpeed;
    }

    private void DemonKill()
    {

    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Vector3 demonStartingPosition = transform.position + -transform.forward * demonStartDistance;
        Gizmos.DrawWireSphere(demonStartingPosition, 1);

        Gizmos.color = Color.red;
        Vector3 demonCurrentPosition = transform.position + -transform.forward * demonDistance;
        Gizmos.DrawWireSphere(demonCurrentPosition, 1);
    }
#endif
}
