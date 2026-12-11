using NUnit.Framework;
using UnityEngine;
using Range = UnityEngine.RangeAttribute;
using Random = UnityEngine.Random;
using System;

public class HydraulicSystem : MonoBehaviour
{
    public static event Action<float> OnIntegrityChange;

    [SerializeField] private Transform leverGroup;

    [SerializeField] private float leverRotationSpeed;
    private float leverRotationAmount;
    [Range(0f, 100f)]
    [SerializeField] private float burstChance;
    [Space(10)]
    [SerializeField] private float startingBurstChanceFrequancy;
    [SerializeField] private float endBurstChanceFrequancy;

    private float hydraulicIntegrity;

    private float burstTimer;

    private float burstChanceFrequency;

    private PipeLever[] pipeLevers;

    private VehicleDamageState lastDamageStateUpdate = VehicleDamageState.Normal;

    private float normalHydraulicThreshold = 0.60f;
    private float deterioratedHydraulicThreshold = 0.30f;

    private void Awake()
    {
        GetAndSetPipeData();
    }

    private void Update()
    {
        SetBurstChanceFrequency();

        UpdateLevers();

        PipeBurstTiming();

        CalculateHydraulicIntegrity();

        HydraulicStateCheck();
    }

    private void HydraulicStateCheck()
    {
        if (hydraulicIntegrity >= normalHydraulicThreshold)
        {
            if (lastDamageStateUpdate != VehicleDamageState.Normal)
            {
                lastDamageStateUpdate = VehicleDamageState.Normal;
                VehicleManager.Instance.SetDamagedState(VehicleDamageState.Normal);
            }
        }
        else if (hydraulicIntegrity < normalHydraulicThreshold && hydraulicIntegrity >= deterioratedHydraulicThreshold)
        {
            if (lastDamageStateUpdate != VehicleDamageState.Deteriorated)
            {
                lastDamageStateUpdate = VehicleDamageState.Deteriorated;
                VehicleManager.Instance.SetDamagedState(VehicleDamageState.Deteriorated);
            }
        }
        else
        {
            if (lastDamageStateUpdate != VehicleDamageState.BadlyDamaged)
            {
                lastDamageStateUpdate = VehicleDamageState.BadlyDamaged;
                VehicleManager.Instance.SetDamagedState(VehicleDamageState.BadlyDamaged);
            }
        }
    }

    private float CalculateRotationAmount()
    {
        return 360f / pipeLevers.Length;
    }

    private void GetAndSetPipeData()
    {
        pipeLevers = GetComponentsInChildren<PipeLever>();

        leverRotationAmount = CalculateRotationAmount();

        foreach (var lever in pipeLevers)
        {
            lever.SetRotations(leverRotationAmount);
            lever.SetRotationSpeed(leverRotationSpeed);
        }
    }

    private void SetBurstChanceFrequency()
    {
        burstChanceFrequency = ProgressionManager.Instance.ConvertValueByProgress(startingBurstChanceFrequancy, endBurstChanceFrequancy);
    }

    private void UpdateLevers()
    {
        foreach(var lever in pipeLevers)
        {
            lever.RotateLever();
        }
    }

    private void CalculateHydraulicIntegrity()
    {
        hydraulicIntegrity = 0;

        foreach (var lever in pipeLevers)
        {
            if(lever.Integrity == 1)
                hydraulicIntegrity += 1;
        }

        hydraulicIntegrity /= pipeLevers.Length;
        hydraulicIntegrity *= 100;

        OnIntegrityChange?.Invoke(hydraulicIntegrity);
    }

    private void PipeBurstTiming()
    {
        burstTimer += Time.deltaTime;
        if(burstTimer >= burstChanceFrequency)
        {
            burstTimer = 0;
            BurstRandomPipe();
        }
    }

    private void BurstRandomPipe()
    {
        if(Random.Range(0f, 100f) <= burstChance)
        {
            PipeLever backupLever = null;
            int randomIndex = Random.Range(0, pipeLevers.Length);
            for (int i = 0; i < pipeLevers.Length; i++)
            {
                if(pipeLevers[i].Integrity > 0)
                    backupLever = pipeLevers[i];

                if (i == randomIndex)
                {
                    pipeLevers[i].BurstPipe();
                    return;
                }
            }

            if (backupLever != null) backupLever.BurstPipe();
        }
    }
}
