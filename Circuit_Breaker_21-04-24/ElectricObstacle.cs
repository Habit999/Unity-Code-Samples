using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElectricObstacle : MonoBehaviour
{
	public bool disabled;
	
	[SerializeField] float pushBackForce;
	
	Transform player;
		
	void Update()
	{
		if(player == null && GameObject.FindWithTag("Player") != null)
		{
			player = GameObject.FindWithTag("Player").transform;
		}
	}
	
	void Hit(Vector3 hitPoint)
	{
		Vector3 playerDir = player.position - hitPoint;
		float dotproduct = Vector3.Dot(transform.forward, playerDir);
		if(dotproduct > 0.2)
		{
			PlayerMovement._additionalForce += transform.forward * pushBackForce * Time.deltaTime * 1000;
		}
		else if(dotproduct < 0.2)
		{
			PlayerMovement._additionalForce += -transform.forward * pushBackForce * Time.deltaTime * 1000;
		}
		else return;
	}
	
	void OnCollisionEnter(Collision col)
	{
		if(col.gameObject.tag == "Player")
		{
			AkSoundEngine.PostEvent("Ev_Electric_Fence_Hit", gameObject);
			if(!disabled) Hit(col.GetContact(col.contacts.Length - 1).point);
		}
	}
	
	void OnDrawGizmos()
	{
		Gizmos.color = Color.white;
		Gizmos.DrawLine(transform.position, transform.position + transform.forward * 3);
	}
}
