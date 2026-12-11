using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controls the arm animations (sorry you had to see this the anims are locked to the object)
/// </summary>

public class ArmManager : MonoBehaviour
{
	public enum ARMSTATE {Idle, Jump, Run, Slide, Walk, Wallrun};
	public static ARMSTATE ArmState;
	
	[SerializeField] GameObject arm_Idle;
	[SerializeField] GameObject arm_Jump;
	[SerializeField] GameObject arm_Run;
	[SerializeField] GameObject arm_Slide;
	[SerializeField] GameObject arm_Walk;
	[SerializeField] GameObject arm_Wallrun;
	
	void Start()
	{
		ArmState = ARMSTATE.Idle;
	}
	
	void Update()
	{
		if(ArmState == ARMSTATE.Idle) arm_Idle.SetActive(true);
		else arm_Idle.SetActive(false);
		
		if(ArmState == ARMSTATE.Jump) arm_Jump.SetActive(true);
		else arm_Jump.SetActive(false);
		
		if(ArmState == ARMSTATE.Run) arm_Run.SetActive(true);
		else arm_Run.SetActive(false);
		
		if(ArmState == ARMSTATE.Slide) arm_Slide.SetActive(true);
		else arm_Slide.SetActive(false);
		
		if(ArmState == ARMSTATE.Walk) arm_Walk.SetActive(true);
		else arm_Walk.SetActive(false);
		
		if(ArmState == ARMSTATE.Wallrun) arm_Wallrun.SetActive(true);
		else arm_Wallrun.SetActive(false);
	}
}
