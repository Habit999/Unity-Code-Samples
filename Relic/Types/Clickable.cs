using Unity.VisualScripting;
using UnityEngine;

public abstract class Clickable : MonoBehaviour
{
    [SerializeField] protected FocusedSystem system;
    protected bool isClickable;

    protected virtual void Start()
    {
        CameraController.Instance.OnCameraFocusChange += SetClickable;
    }

    protected virtual void OnDestroy()
    {
        CameraController.Instance.OnCameraFocusChange -= SetClickable;
    }

    public abstract void Click();

    protected void SetClickable(FocusedSystem focusedSystem)
    {
        isClickable = focusedSystem == system;
    }
}
