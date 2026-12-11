using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destructible : MonoBehaviour
{
	[Header("Adding the SWITCH script will allow the disabling of objects")]
	[Space(10)]
	[SerializeField] float breakingForce = 100;
	
	Transform[] fractures;
	
	BoxCollider objectCollider;
	
	void Awake()
	{
		objectCollider = GetComponent<BoxCollider>();
		
		fractures = new Transform[transform.childCount];
		for(int i = 0; i < transform.childCount; i++)
		{
			fractures[i] = transform.GetChild(i);
		}
	}
	
	public void Break(Vector3 breakPoint)
	{
		objectCollider.enabled = false;
		AkSoundEngine.PostEvent("Play_SFX_OBJECT_BREAK", GameObject.Find("Main Camera"));
		foreach(Transform fracture in fractures)
		{
			fracture.parent = null;
			fracture.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None;
			fracture.GetComponent<Rigidbody>().excludeLayers = LayerMask.GetMask("Player");
			fracture.gameObject.GetComponent<Rigidbody>().velocity = Camera.main.transform.forward * breakingForce;
		}
		
		if(GetComponent<Switch>() != null) GetComponent<Switch>().DisableConnected();
	}
	
	//Temp until CB is finished
	void OnCollisionEnter(Collision col)
	{
		if (col.gameObject.tag == "Player" && CircuitBreaker._isCircuitBreaking)
		{
			print("object collided");
			Break(col.GetContact(col.contacts.Length - 1).point);
		}
	}
}
