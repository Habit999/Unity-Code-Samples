using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Used with destructible objects to disable obstacles and/or enemies
/// </summary>

public class Switch : MonoBehaviour
{
	public enum SWITCHMODE {DisableMechanicMode, ToggleObjectMode};
	public SWITCHMODE SwitchMode = SWITCHMODE.DisableMechanicMode;
	
	[SerializeField] List<GameObject> disableObjects = new List<GameObject>();
	
	public void DisableConnected()
	{
		switch(SwitchMode)
		{
			case SWITCHMODE.DisableMechanicMode:
				MechanicMode();
				break;
				
			case SWITCHMODE.ToggleObjectMode:
				ToggleMode();
				break;
				
			default:
				print("Switch Error");
				break;
		}
		
	}
	
	void MechanicMode()
	{
		foreach(GameObject disableObj in disableObjects)
		{
			if(disableObj.GetComponent<Turret>() != null)
			{
				disableObj.GetComponent<Turret>().disabled = !disableObj.GetComponent<Turret>().disabled;
			}
			
			if(disableObj.GetComponent<ElectricObstacle>() != null)
			{
				//disableObj.GetComponent<ElectricObstacle>().disabled = !disableObj.GetComponent<ElectricObstacle>().disabled;
				disableObj.SetActive(false);
			}
			
			if(disableObj.GetComponent<WallTrigger>() != null)
			{
				disableObj.GetComponent<WallTrigger>().disabled = !disableObj.GetComponent<WallTrigger>().disabled;
			}
		}
	}
	
	void ToggleMode()
	{
		foreach(GameObject disableObj in disableObjects)
		{
			disableObj.SetActive(!disableObj.activeSelf);
		}
	}
}
