using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class groundCheck : MonoBehaviour
{
	bool isGrounded;
	
	void Start()
	{
		isGrounded = false;
	}
	
	void Update()
	{
		transform.position = transform.parent.GetChild(1).position;
	}
	
	void OnTriggerStay(Collider col)
	{
		if(col.gameObject.tag == "Ground")
		{
			isGrounded = true;
		}
		
		Vector3 movement = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
		if(col.gameObject.tag == "SoundTrigger" && isGrounded && movement != new Vector3(0, 0, 0))
		{
			col.gameObject.GetComponent<footstepAudioManager>().triggerAudioQueue();
		}
		
		/*else if(col.gameObject != null && movement == new Vector3(0, 0, 0))
		{
			col.gameObject.GetComponent<footstepAudioManager>().cutAudioQueue();
		}*/
	}
	
	void OnTriggerExit(Collider other)
	{
		if(other.gameObject.tag == "Ground")
		{
			isGrounded = false;
		}
	}
}
