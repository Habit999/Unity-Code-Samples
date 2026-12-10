using UnityEngine;

public class ScoopControls : Clickable
{
    [HideInInspector] public FuelScoop fuelScoop;

    private enum ScoopControl
    {
        JoyStick, 
        ToggleScoop
    }

    [SerializeField] private ScoopControl scoopControl;

    private bool isScoopDown;

    public override void Click()
    {
        if (!isClickable)
            return;

        if (scoopControl == ScoopControl.JoyStick)
        {
            InputManager.MouseInput += InputMouseControls;
        }
        else if (scoopControl == ScoopControl.ToggleScoop)
        {
            isScoopDown = !isScoopDown;
            fuelScoop.TakeConsoleInput(isScoopDown);
        }

        InputManager.OnMouseUp += MouseUp;
    }

    private void MouseUp()
    {
        InputManager.OnMouseUp -= MouseUp;

        if(scoopControl == ScoopControl.JoyStick)
        {
            InputManager.MouseInput -= InputMouseControls;
        }
    }

    private void InputMouseControls(Vector2 mouseInput)
    {
        fuelScoop.TakeConsoleInput(mouseInput.x);
    }
}
