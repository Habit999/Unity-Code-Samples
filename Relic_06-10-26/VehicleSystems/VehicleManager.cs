using System;
using UnityEngine;

public enum VehicleMovingState
{
    Idle,
    Running
}

public enum VehicleDamageState
{
    Normal,
    Deteriorated,
    BadlyDamaged
}

public class VehicleManager : MonoBehaviour
{
    public static VehicleManager Instance { get; private set; }

    public static event Action<float> OnBroadcastSpeed;
    public static event Action OnFuelEmpty;

    public float Fuel { get { return fuel; } private set { fuel = Mathf.Clamp(value, 0f, 100f); } }
    private float fuel;

    public static event Action<float> OnFuelChanged;

    
    private VehicleMovingState movingState = VehicleMovingState.Idle;
    private VehicleDamageState damageState = VehicleDamageState.Normal;

    //[SerializeField] private float animationSpeedMultiplier = 1f;
    [SerializeField] private float fastSpeed = 10f;
    [SerializeField] private float slowSpeed = 10f;
    [SerializeField] private float fastFuelConsumption = 1f;
    [SerializeField] private float slowFuelConsumption = 0.5f;

    [Space(10)]
    [SerializeField] private float lowFuelThreshold = 20f;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource[] vehicleRunningAudioSources;
    private int[] runningClipIDs = new int[] { -1 };
    [SerializeField] private AudioSource vehicleIdleAudioSource;
    private int idleClipID = -1;
    [SerializeField] private AudioSource badlyDamagedAudioSource;
    private int badlyDamagedClipID = -1;
    [SerializeField] private AudioSource deterioratedHydraulicsAudioSource;
    private int deterioratedHydraulicsClipID = -1;
    [Space(5)]
    [SerializeField] private AudioClip lowFuelAudioClip;
    private int lowFuelAudioSourceID = -1;



    private float currentSpeed;
    private float currentFuelConsumption;

    private Animator animator;

    [ContextMenu("Set Vehicle State to Running")]
    public void SetStateRunning()
    {
        SetMovingState(VehicleMovingState.Running);
    }

    [ContextMenu("Set Vehicle State to Idle")]
    public void SetStateIdle()
    {
        SetMovingState(VehicleMovingState.Idle);
    }

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else Destroy(gameObject);

        //animator = GetComponent<Animator>();

        SetSpeedFast(true);

        AddFuel(100f);

        //animator.SetFloat("Speed", currentSpeed * animationSpeedMultiplier);
        //PressureSystem.OnPressureCritical += ToggleBrokenAnimation;
    }

    private void Start()
    {
        SetMovingState(VehicleMovingState.Running);
        SetDamagedState(VehicleDamageState.Normal);
    }

    private void OnDestroy()
    {
        //PressureSystem.OnPressureCritical -= ToggleBrokenAnimation;
    }

    private void Update()
    {
        MoveVehicle();
    }

    private void SetMovingState(VehicleMovingState newState)
    {
        movingState = newState;

        // Running sound
        if (movingState != VehicleMovingState.Running && runningClipIDs[0] != -1)
        {
            foreach (var clipID in runningClipIDs)
            {
                SoundFXManager.Instance.StopSoundFX(clipID);
            }
            runningClipIDs = new int[] { -1 };
        }
        else if (movingState == VehicleMovingState.Running)
        {
            runningClipIDs = SoundFXManager.Instance.PlaySoundFX(vehicleRunningAudioSources, transform, false);
        }

        // Idle sound
        if (movingState != VehicleMovingState.Idle && idleClipID != -1)
        {
            SoundFXManager.Instance.StopSoundFX(idleClipID);
            idleClipID = -1;
        }
        else if (movingState == VehicleMovingState.Idle)
        {
            idleClipID = SoundFXManager.Instance.PlaySoundFX(vehicleIdleAudioSource, transform, false);
        }
    }

    public void SetDamagedState(VehicleDamageState newState)
    {
        damageState = newState;

        if (damageState == VehicleDamageState.Deteriorated)
        {
            deterioratedHydraulicsClipID = SoundFXManager.Instance.PlaySoundFX(deterioratedHydraulicsAudioSource, transform, false);
        }
        else if (damageState != VehicleDamageState.Deteriorated && deterioratedHydraulicsClipID != -1)
        {
            SoundFXManager.Instance.StopSoundFX(deterioratedHydraulicsClipID);
            deterioratedHydraulicsClipID = -1;
        }

        if (damageState == VehicleDamageState.BadlyDamaged)
        {
            badlyDamagedClipID = SoundFXManager.Instance.PlaySoundFX(badlyDamagedAudioSource, transform, false);
        }
        else if (damageState != VehicleDamageState.BadlyDamaged && badlyDamagedClipID != -1)
        {
            SoundFXManager.Instance.StopSoundFX(badlyDamagedClipID);
            badlyDamagedClipID = -1;
        }
    }

    public void AddFuel(float amount)
    {
        Fuel += amount;
        OnFuelChanged?.Invoke(Fuel);

        if(Fuel > lowFuelThreshold && lowFuelAudioSourceID != -1)
        {
            SoundFXManager.Instance.StopSoundFX(lowFuelAudioSourceID);
            lowFuelAudioSourceID = -1;
        }
    }

    public void RemoveFuel(float amount)
    {
        Fuel -= amount;
        OnFuelChanged?.Invoke(Fuel);

        if (Fuel <= lowFuelThreshold && Fuel > 0 && lowFuelAudioSourceID == -1)
        {
            lowFuelAudioSourceID = SoundFXManager.Instance.PlaySoundFX(lowFuelAudioClip, transform.position, 1, false);
        }
        else if (Fuel <= 0 && lowFuelAudioSourceID == -1)
        {
            SoundFXManager.Instance.StopSoundFX(lowFuelAudioSourceID);
            lowFuelAudioSourceID = -1;

            SetStateIdle();
            OnFuelEmpty?.Invoke();
        }
    }

    private void MoveVehicle()
    {
        OnBroadcastSpeed?.Invoke(currentSpeed * Time.deltaTime);

        if (Fuel > 0)
        {
            RemoveFuel(currentFuelConsumption * Time.deltaTime);
        }
        else
        {
            currentSpeed = 0;
        }
    }

    public void SetSpeedFast(bool isFast)
    {
        currentSpeed = isFast ? fastSpeed : slowSpeed;
        currentFuelConsumption = isFast ? fastFuelConsumption : slowFuelConsumption;

        //animator.SetFloat("Speed", currentSpeed * animationSpeedMultiplier);
    }

    private void ToggleBrokenAnimation(bool isBroken)
    {
        animator.SetBool("IsBroken", isBroken);
    }
}
