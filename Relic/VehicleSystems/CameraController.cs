using System;
using UnityEngine;

public enum FocusedSystem
{
    MainConsole,
    Terminal,
    FuelScoop,
    PressureSystem
}

public class CameraController : MonoBehaviour
{
    public static CameraController Instance { get; private set; }

    [HideInInspector] public FocusedSystem CurrentFocusedSystem;

    public event Action<FocusedSystem> OnCameraFocusChange;

    [SerializeField] private GameObject[] cameras;
    private int currentCameraIndex = 0;

    private GameObject focusedCamera;

    private Clickable currentHoveredClickable;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else Destroy(gameObject);

        for(int i = 0; i < cameras.Length; i++)
        {
            if(i == currentCameraIndex)
            {
                cameras[i].SetActive(true);
            }
            else
            {
                cameras[i].SetActive(false);
            }
        }
    }

    private void Start()
    {
        currentCameraIndex = 0;
        ChangeFocusedSystem();

        InputManager.OnMouseDown += MouseDown;
    }

    private void OnDisable()
    {
        InputManager.OnMouseDown -= MouseDown;
    }

    private void Update()
    {
        MouseInteraction();
    }

    private void MouseInteraction()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100))
        {
            Clickable mouseTarget = hit.collider.gameObject.GetComponent<Clickable>();
            if (mouseTarget != null)
            {
                // New target is hovered
                if(currentHoveredClickable != mouseTarget)
                {
                    // Unhover old target
                    if (currentHoveredClickable != null && currentHoveredClickable is HoverAndClickable hoveredClickable)
                    {
                        hoveredClickable.ToggleHover(false);
                    }

                    // Hover new target
                    if (mouseTarget is HoverAndClickable hoveredTarget)
                    {
                        hoveredTarget.ToggleHover(true);
                    }

                    // Set new target as current
                    currentHoveredClickable = mouseTarget;
                }
            }
            else
            {
                if (currentHoveredClickable != null && currentHoveredClickable is HoverAndClickable hoveredClickable)
                {
                    hoveredClickable.ToggleHover(false);
                }
                currentHoveredClickable = null;
            }
        }
        else
        {
            if (currentHoveredClickable != null && currentHoveredClickable is HoverAndClickable hoveredClickable)
            {
                hoveredClickable.ToggleHover(false);
            }
            currentHoveredClickable = null;
        }
    }

    public void MouseDown()
    {
        currentHoveredClickable?.Click();
    }

    public void CameraRight()
    {
        cameras[currentCameraIndex].SetActive(false);
        currentCameraIndex = currentCameraIndex + 1 >= cameras.Length ? 0 : currentCameraIndex + 1;
        cameras[currentCameraIndex].SetActive(true);

        ChangeFocusedSystem();
    }

    public void CameraLeft()
    {
        cameras[currentCameraIndex].SetActive(false);
        currentCameraIndex = currentCameraIndex - 1 < 0 ? cameras.Length - 1 : currentCameraIndex - 1;
        cameras[currentCameraIndex].SetActive(true);

        ChangeFocusedSystem();
    }

    public void FocusCamera(GameObject targetCam)
    {
        MainUIManager.Instance.SetInterfaceState(InterfaceState.Focused);
        cameras[currentCameraIndex].SetActive(false);
        focusedCamera = targetCam;
        targetCam.SetActive(true);
    }

    public void UnfocusCamera()
    {
        if (focusedCamera != null)
        {
            MainUIManager.Instance.SetInterfaceState(InterfaceState.Default);
            focusedCamera.SetActive(false);
            cameras[currentCameraIndex].SetActive(true);
            focusedCamera = null;
        }
    }

    private void ChangeFocusedSystem()
    {
        FocusedSystem newFocusedSystem = FocusedSystem.MainConsole;
        if (currentCameraIndex == 0)
        {
            newFocusedSystem = FocusedSystem.MainConsole;
        }
        else if (currentCameraIndex == 1)
        {
            newFocusedSystem = FocusedSystem.Terminal;
        }
        else if (currentCameraIndex == 2)
        {
            newFocusedSystem = FocusedSystem.FuelScoop;
        }
        else if (currentCameraIndex == 3)
        {
            newFocusedSystem = FocusedSystem.PressureSystem;
        }
        else return;

        CurrentFocusedSystem = newFocusedSystem;
        OnCameraFocusChange?.Invoke(CurrentFocusedSystem);
    }
}
