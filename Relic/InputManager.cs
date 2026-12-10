using System;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static event Action OnMouseDown;
    public static event Action OnMouseUp;

    public static event Action OnEscapePressed;

    public static event Action<Vector2> MouseInput;

    public static event Action OnKeyUp;
    public static event Action OnKeyDown;
    public static event Action OnSelect;

    public static event Action OnSpaceDown;
    public static event Action OnSpaceUp;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            OnMouseDown?.Invoke();
        }
        if (Input.GetMouseButtonUp(0))
        {
            OnMouseUp?.Invoke();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OnEscapePressed?.Invoke();
        }

        Vector2 mouseInput = Vector2.zero;
        mouseInput.x = Input.GetAxis("Mouse X");
        mouseInput.y = Input.GetAxis("Mouse Y");
        if (mouseInput.magnitude > 0)
        {
            MouseInput?.Invoke(mouseInput);
        }

        if(Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            OnSelect?.Invoke();
        }

        if(Input.GetKeyDown(KeyCode.UpArrow))
        {
            OnKeyUp?.Invoke();
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            OnKeyDown?.Invoke();
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            OnSpaceDown?.Invoke();
        }
        if (Input.GetKeyUp(KeyCode.Space))
        {
            OnSpaceUp?.Invoke();
        }
    }
}
