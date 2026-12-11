using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wallrunnable : MonoBehaviour
{
	[SerializeField] BoxCollider wallrunZone;
	
	bool buffer;
	
	void Awake()
	{
		buffer = false;
	}
	
	void OnTriggerEnter(Collider stayTrig)
	{
		if(stayTrig.gameObject.tag == "Player" && !buffer)
		{
			PlayerMovement._canWallRun = true;
		}
	}
	
	void OnTriggerExit(Collider exitTrig)
	{
		if(exitTrig.gameObject.tag == "Player" && !buffer)
		{
			PlayerMovement._canWallRun = false;
		}
	}
	
	public IEnumerator JumpBuffer()
	{
		buffer = true;
		wallrunZone.enabled = false;
		yield return new WaitForSeconds(0.1f);
		wallrunZone.enabled = true;
		buffer = false;
	}
}
