using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class povCam : MonoBehaviour
{
	////CAM ROTATION ////
	[SerializeField] float cameraSensitivity;
	[SerializeField] float camOffset;
	[SerializeField] Transform playerBody;
	public bool canLook;
	
	Vector3 tempRotation;
	Quaternion camRotation;
	////
	
	void Start()
	{
		canLook = true;
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
	}
	
	void Update()
	{
		if(canLook)
		{
			////CAM ROTATION////
			transform.position = playerBody.position + new Vector3(0, camOffset, 0);
			
			float mouseX = Input.GetAxis("Mouse X");
			float mouseY = Input.GetAxis("Mouse Y");
			
			tempRotation += new Vector3(-mouseY, mouseX, 0) * cameraSensitivity * Time.deltaTime;
			tempRotation.x = Mathf.Clamp(tempRotation.x, -60, 60);
			camRotation.eulerAngles = tempRotation;
			
			playerBody.eulerAngles = new Vector3(0, tempRotation.y, 0);
			transform.rotation = camRotation;
			////
		}
	}
}
