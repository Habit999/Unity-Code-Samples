using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuInput : MonoBehaviour
{
	#region Events
	public delegate void LeftMouseDownEvent();
	public static event LeftMouseDownEvent OnLeftMouseDownEvent;
	
	public delegate void LeftMouseUpEvent();
	public static event LeftMouseUpEvent OnLeftMouseUpEvent;
	#endregion
	
	#region Variables
	#endregion
	
	#region Keys
	public int mousePrimary = 0;
	#endregion

	void Update()
	{
		#region Event Triggers
		if(Input.GetMouseButtonDown(mousePrimary)) OnLeftMouseDownEvent();
		
		if(Input.GetMouseButtonUp(mousePrimary)) OnLeftMouseUpEvent();
		#endregion
	}
}

