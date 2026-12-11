using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Task_birdFeeder : MonoBehaviour
{
	[SerializeField] taskManager sceneManager;
	[SerializeField] int taskNumber;
	
	public void triggerTaskComplete()
	{
		transform.GetChild(0).gameObject.SetActive(true);
		sceneManager.taskComplete(taskNumber - 1);
	}
}
