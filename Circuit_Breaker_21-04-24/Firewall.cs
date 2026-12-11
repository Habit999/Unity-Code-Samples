using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Firewall : MonoBehaviour
{
	public static Firewall instance;
	
	[SerializeField] Vector3 moveDirection;
	
	Vector3 startPoint;
	
	bool startMoving;
	
	public void ResetWall()
	{
		transform.position = startPoint;
        gameObject.SetActive(false);
    }
	
	void Awake()
	{
		if(instance == null) instance = this;
		else Destroy(this.gameObject);
		
		startPoint = transform.position;
		
		startMoving = false;
		
		gameObject.SetActive(false);
	}
	
	void OnEnable()
	{
		startMoving = true;
	}
	
	void Update()
	{
		if(startMoving)
		{
			transform.position += moveDirection * Time.deltaTime;
		}
	}
	
	void OnTriggerEnter(Collider col)
	{
		if(col.gameObject.tag == "Player")
		{
			CheckpointManager.Respawn(col.gameObject);
		}
	}
	
	void OnDrawGizmos()
	{
		Gizmos.color = Color.green;
		Gizmos.DrawLine(transform.position, transform.position + moveDirection);
	}

	
}
