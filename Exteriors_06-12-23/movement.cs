using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movement : MonoBehaviour
{
	[SerializeField] float moveSpeed;
	[SerializeField] float sprintMultiplier;
	public bool canMove;
	
	GameObject playerBody;
	Rigidbody playerRB;
	//Vector3 tempVelocity;
	Vector3 newPosition;
	
	float horizontal;
	float vertical;
	
	void Start()
	{
		canMove = true;
		
		playerBody = transform.GetChild(1).gameObject;
		playerRB = playerBody.GetComponent<Rigidbody>();
	}

	void Update()
	{
		if(canMove)
		{
			horizontal = Input.GetAxis("Horizontal");
			vertical = Input.GetAxis("Vertical");
			
			if(Input.GetKey(KeyCode.LeftShift))
			{
				float sprintSpeed = moveSpeed * sprintMultiplier;
				newPosition = Camera.main.transform.forward * vertical * sprintSpeed * Time.deltaTime;
				newPosition.y -= newPosition.y;
				transform.position += newPosition;
				transform.position += Camera.main.transform.right * horizontal * sprintSpeed * Time.deltaTime;
			}
			else
			{
				newPosition = Camera.main.transform.forward * vertical * moveSpeed * Time.deltaTime;
				newPosition.y -= newPosition.y;
				transform.position += newPosition;
				transform.position += Camera.main.transform.right * horizontal * moveSpeed * Time.deltaTime;
			}
		}
		
	}
	
	/*void FixedUpdate()
	{
		tempVelocity = (playerBody.transform.forward * vertical + playerBody.transform.right * horizontal) * moveSpeed * Time.deltaTime;
		tempVelocity.y = -2;
		playerRB.velocity = tempVelocity;
	}*/
}
