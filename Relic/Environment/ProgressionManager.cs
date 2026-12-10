using System;
using UnityEngine;

public class ProgressionManager : MonoBehaviour
{
    public static ProgressionManager Instance { get; private set; }

    public static event Action<float> OnProgressionChanged;

    [SerializeField] private float endGameDistance;
    public static float CurrentDistance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        VehicleManager.OnBroadcastSpeed += ProgressDistance;
    }

    private void OnDisable()
    {
        VehicleManager.OnBroadcastSpeed -= ProgressDistance;
    }

    private void ProgressDistance(float progression)
    {
        CurrentDistance += progression;
        OnProgressionChanged?.Invoke(endGameDistance - CurrentDistance);
    }

    public float ConvertValueByProgress(float startValue, float endValue)
    {
        float progress = Mathf.Clamp01(CurrentDistance / endGameDistance);
        return Mathf.Lerp(startValue, endValue, progress);
    }
}
