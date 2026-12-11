using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Task_bulbFix : MonoBehaviour
{
	[SerializeField] taskManager sceneManager;
	[SerializeField] int taskNumber;
	
	void triggerTaskComplete()
	{
		GetComponent<AudioSource>().Play();
		sceneManager.taskComplete(taskNumber - 1);
	}
}
