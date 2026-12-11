using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventsNPC : MonoBehaviour
{
	[SerializeField] int completeTasksToTrigger;
	[SerializeField] taskManager sceneManager;
	[SerializeField] string taskToAdd;
	[Space(5)]
	[SerializeField] Transform lookPoint;
	[SerializeField] Transform standPoint;
	
	GameObject player;
	GameObject playerCam;
	
	[SerializeField] Animator pathAnimator;
	[SerializeField] Animator npcAnimator;

	[SerializeField] EventsNPC previousNPC;
	[HideInInspector] public bool npcWalkingIn;
	
	bool npcWaitingToBeCalled;
	bool npcWaiting;
	bool exit;
	
	void Start()
	{
		exit = false;
		npcWalkingIn = false;
		npcWaiting = false;
		player = GameObject.FindWithTag("Player");
		playerCam = player.transform.GetChild(0).GetChild(0).gameObject;
		
		pathAnimator = gameObject.GetComponent<Animator>();
		npcAnimator = transform.GetChild(0).gameObject.GetComponent<Animator>();
	}
	
	void Update()
	{
		if(previousNPC.npcWaiting == true || npcWalkingIn == true)
		{
			npcWaitingToBeCalled = true;
		}
		else
		{
			npcWaitingToBeCalled=false;
		}

		if(sceneManager.completedTaskCount >= completeTasksToTrigger && npcWaiting == false && exit == false && previousNPC.npcWalkingIn == false && previousNPC.npcWaiting == false && previousNPC.npcWaitingToBeCalled == false)
		{
			pathAnimator.SetBool("followPath", true);
			npcAnimator.SetBool("isWalking", true);
			npcWalkingIn = true;
		}
		else if(npcWaiting)
		{
			npcAnimator.SetBool("isWalking", false);
			npcWalkingIn = false;
		}
	}
	
	void OnTriggerEnter(Collider col)
	{
		if(npcWaiting && col.gameObject.tag == "PlayerBody")
		{
			print(4);
			player.GetComponent<movement>().canMove = false;
			playerCam.GetComponent<povCam>().canLook = false;
			
			Vector3 moveDirection = (standPoint.position - player.transform.GetChild(1).position).normalized * 5 * Time.deltaTime;
			player.transform.GetChild(1).position += new Vector3(moveDirection.x, 0, moveDirection.z);
			
			playerCam.transform.LookAt(lookPoint, playerCam.transform.up);
			
			//Exacute dialogue
			GetComponent<DialogueNPC>().StartDialogue();
		}
	}
	
	void TriggerWaiting()
	{
		npcWaiting = true;
		npcAnimator.SetBool("isWalking", false);
		npcWalkingIn = false;
	}
	
	public void ExitDialogue()
	{
		player.GetComponent<movement>().canMove = true;
		playerCam.GetComponent<povCam>().canLook = true;
		
		if(taskToAdd != "")
		{
			sceneManager.addTask(taskToAdd);
		}
		
		exit = true;
		npcWaiting = false;
		pathAnimator.SetBool("followPath", false);
		npcAnimator.SetBool("isWalking", true);
	}
}
