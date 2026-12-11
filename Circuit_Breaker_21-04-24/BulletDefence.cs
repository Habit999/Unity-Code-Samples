using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletDefence : MonoBehaviour
{
	[SerializeField] GameObject leftHue;
	[SerializeField] GameObject rightHue;
	[Space(5)]
	[Tooltip("Time before slowed; Time it takes to react to bullet")]
	[SerializeField] float reactionTime;
	[Tooltip("Percentage of speed decrease")]
	[SerializeField] [Range(0, 1)] float speedPenalty;
	
	PlayerMovement movementScript;
	
	IEnumerator defenceRoutine;
	
	bool isDefending;
	
	void Start()
	{
		isDefending = false;
		
		movementScript = transform.parent.gameObject.GetComponent<PlayerMovement>();
	}
	
	void Update()
	{
		if(!isDefending)
		{
			leftHue.SetActive(false);
			rightHue.SetActive(false);
		}
		
		CheckReaction();
	}
	
	void CheckReaction()
	{
		// Either of these could trigger Audio?
		if(isDefending && Input.GetKeyDown(Controls.DefenceLeft) && leftHue.activeSelf)
		{
			StopCoroutine(defenceRoutine);
			isDefending = false;
		}
		else if(isDefending && Input.GetKeyDown(Controls.DefenceRight) && rightHue.activeSelf)
		{
			StopCoroutine(defenceRoutine);
			isDefending = false;
		}
	}
	
	IEnumerator DefenceTiming()
	{
		yield return new WaitForSeconds(reactionTime);
		if(isDefending) PlayerMovement._playerRB.velocity *= speedPenalty;
		isDefending = false;
		
		// Slow Down Audio?
	}
	
	void OnTriggerEnter(Collider col)
	{
		if(col.gameObject.layer == LayerMask.NameToLayer("Bullet") && !isDefending)
		{
			defenceRoutine = DefenceTiming();
			StartCoroutine(defenceRoutine);
			isDefending = true;
			Destroy(col.gameObject);
			
			if(Vector3.Dot(movementScript._playerBody.right, col.transform.position - transform.position) < 0)
				leftHue.SetActive(true);
			if(Vector3.Dot(movementScript._playerBody.right, col.transform.position - transform.position) > 0)
				rightHue.SetActive(true);
		}
	}
}
