using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
	[SerializeField] float mouseSensitivity;
	
	Transform playerBody;
	
	float mouseX;
	float mouseY;
	
	void OnEnable()
	{
		Cursor.visible = false;
		Cursor.lockState = CursorLockMode.Locked;
		
		playerBody = GetComponent<PlayerMovement>()._playerBody;
	}
	
	void OnDisable()
	{
		Cursor.visible = true;
		Cursor.lockState = CursorLockMode.None;
	}

	void Update()
	{
		if(CircuitBreaker._isCircuitBreaking)
		{
			mouseX += Controls.MouseX * (1 - GetComponent<CircuitBreaker>().turnDampener);
		}
		else mouseX += Controls.MouseX;
		mouseY -= Controls.MouseY;
		mouseY = Mathf.Clamp(mouseY, -90, 90);

		playerBody.rotation = Quaternion.Euler(0, mouseX, 0);
		Camera.main.transform.localRotation = Quaternion.Euler(mouseY, mouseX, 0);
	}
}
