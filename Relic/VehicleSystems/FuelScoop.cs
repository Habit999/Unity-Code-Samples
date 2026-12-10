using UnityEngine;
using UnityEngine.UI;

public class FuelScoop : MonoBehaviour
{

    [SerializeField] private Transform scoopUpTransform;
    [SerializeField] private Transform scoopDownTransform;
    [SerializeField] private Transform scoop;
    [SerializeField] private Slider fuelSlider;

    [Space(10)]
    [SerializeField] private float verticalSpeed = 1f;
    [SerializeField] private float horizontalSpeed = 1f;

    [Space(10)]
    [SerializeField] private float maxHorizontal;

    [HideInInspector] public bool IsScoopEnabled { get; private set; }
    private bool isScoopDown;

    private Vector3 targetScoopLocation;
    private Vector3 tempLocation;

    private float verticalProgress;

    private void Start()
    {
        targetScoopLocation = scoopUpTransform.position;

        foreach(var scoopControl in GetComponentsInChildren<ScoopControls>())
        {
            scoopControl.fuelScoop = this;
        }

        VehicleManager.OnFuelChanged += UpdateFuelSlider;
    }

    private void OnDisable()
    {
        VehicleManager.OnFuelChanged -= UpdateFuelSlider;
    }

    private void Update()
    {
        MoveScoop();
    }

    public void TakeConsoleInput(float mouseInput)
    {
        if(IsScoopEnabled)
        {
            float horizontalInput = targetScoopLocation.x + mouseInput * horizontalSpeed * Time.deltaTime;
            horizontalInput = Mathf.Clamp(horizontalInput, scoopDownTransform.position.x - maxHorizontal, scoopDownTransform.position.x + maxHorizontal);
            targetScoopLocation = new Vector3(horizontalInput, targetScoopLocation.y, targetScoopLocation.z);
        }
    }

    public void TakeConsoleInput(bool isScoopEnabled)
    {
        isScoopDown = isScoopEnabled;
        if(!isScoopDown)
        {
            tempLocation.x = targetScoopLocation.x;
        }
        VehicleManager.Instance.SetSpeedFast(!isScoopDown);
    }

    private void MoveScoop()
    {
        if (isScoopDown) verticalProgress += verticalSpeed * Time.deltaTime;
        else
        {
            verticalProgress -= verticalSpeed * Time.deltaTime;
            targetScoopLocation.x = scoopDownTransform.position.x;
        }
        verticalProgress = Mathf.Clamp(verticalProgress, 0, 1);

        targetScoopLocation.y = Mathf.Lerp(scoopUpTransform.position.y, scoopDownTransform.position.y, verticalProgress);
        if(!isScoopDown)
            targetScoopLocation.x = Mathf.Lerp(scoopUpTransform.position.x, tempLocation.x, verticalProgress);

        targetScoopLocation.z = scoopUpTransform.position.z;
        scoop.position = targetScoopLocation;

        if(scoop.position.y == scoopDownTransform.position.y) IsScoopEnabled = true;
        else IsScoopEnabled = false;
    }

    private void UpdateFuelSlider(float fuel)
    {
        fuelSlider.value = fuel / 100;
    }
}
