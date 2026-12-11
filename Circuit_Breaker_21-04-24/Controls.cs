using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Controls : MonoBehaviour
{
	#region Variables
	public static float HorizontalInput;
	public static float VerticalInput;
	
	public static float MouseX;
	public static float MouseY;
	
	public static bool IsClickingLeft;
	public static bool IsClickingRight;
	
	public static bool IsMoving;
	public static bool IsJumping;
	public static bool IsSprinting;
	public static bool IsGrappling;
	public static bool IsCircuitBreaking;
	public static bool IsPausing;
	#endregion
	
	#region Keys
	public static KeyCode BackKey = KeyCode.Escape;
	
	public static KeyCode SpeedUp = KeyCode.W;
	public static KeyCode SlowDown = KeyCode.S;
	
	public static KeyCode RightStrafe = KeyCode.D;
	public static KeyCode LeftStrafe = KeyCode.A;
	
	public static KeyCode Jump = KeyCode.Space;
	
	public static KeyCode Sprint = KeyCode.LeftShift;
	
	public static KeyCode DefenceLeft = KeyCode.Q;
	public static KeyCode DefenceRight = KeyCode.E;
	
	public static int mousePrimary = 0;
	public static int mouseSecondary = 1;
	#endregion
	
	PlayerMovement movementScript;

	void Update()
	{
		if(movementScript == null && GameManager.instance.player != null) movementScript = GameManager.instance.player.GetComponent<PlayerMovement>();
		
		//Movement Axis
		HorizontalInput = Input.GetAxis("Horizontal");
		VerticalInput = Input.GetAxis("Vertical");
		
		//Mouse Axis
		MouseX = Input.GetAxis("Mouse X");
		MouseY = Input.GetAxis("Mouse Y");
		
		//Mouse Buttons
		if(Input.GetMouseButton(mousePrimary)) IsClickingLeft = true;
		else IsClickingLeft = false;
		
		if(Input.GetMouseButton(mousePrimary)) IsClickingLeft = true;
		else IsClickingLeft = false;
		
		//Keyboard Buttons
		if(Input.GetKey(KeyCode.Space)) IsJumping = true;
		else IsJumping = false;
		
		if(Input.GetKey(KeyCode.LeftShift)) IsSprinting = true;
		else IsSprinting = false;
		
		if(Input.GetMouseButton(1)) IsGrappling = true;
		else IsGrappling = false;
		
		if(Input.GetKey(SpeedUp) || Input.GetKey(SlowDown) || Input.GetKey(LeftStrafe) || Input.GetKey(RightStrafe)) IsMoving = true;
		else IsMoving = false;

		if(Input.GetKeyDown(BackKey)) IsPausing = true;
		else IsPausing = false;
		
		//Arm Control
		if(movementScript != null && movementScript.isWallrunning)
		{
			ArmManager.ArmState = ArmManager.ARMSTATE.Wallrun;
		}
		else if(IsJumping)
		{
			ArmManager.ArmState = ArmManager.ARMSTATE.Jump;
		}
		else if(movementScript != null && movementScript.slidingScript.Sliding)
		{
			ArmManager.ArmState = ArmManager.ARMSTATE.Jump;
		}
		else if(IsMoving && Input.GetKey(Sprint))
		{
			ArmManager.ArmState = ArmManager.ARMSTATE.Run;
		}
		else if(IsMoving && !Input.GetKey(Sprint))
		{
			ArmManager.ArmState = ArmManager.ARMSTATE.Walk;
		}
		else ArmManager.ArmState = ArmManager.ARMSTATE.Idle;
	}
}
