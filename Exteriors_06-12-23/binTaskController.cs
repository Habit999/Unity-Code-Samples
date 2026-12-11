using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class binTaskController : MonoBehaviour
{
	[SerializeField] taskManager sceneManager;
	[SerializeField] int binTaskNumber;
	[SerializeField] int recycleBinTaskNumber;
	[Space(5)]
	[SerializeField] int binBagsToComplete;
	[SerializeField] int recycleBagsToComplete;
	
	[HideInInspector] public int recycleBags;
	
	[HideInInspector] public int trashCount;
	
	[SerializeField] GameObject recycleBagPrefab;
	[SerializeField] GameObject binBagPrefab;
	
	[HideInInspector] public bool startRecycleTask;
	[HideInInspector] public bool startBinTask;

	bool bagTaskComplete;
	bool recycleTaskComplete;
	
	void Start()
	{
		trashCount = 0;
		bagTaskComplete = false;
		recycleTaskComplete = false;
	}
	
	void Update()
	{
		if(trashCount >= binBagsToComplete && bagTaskComplete == false)
		{
			sceneManager.taskComplete(binTaskNumber - 1);
			bagTaskComplete = true;
		}
		
		if(recycleBags >= recycleBagsToComplete && recycleTaskComplete == false)
		{
			sceneManager.taskComplete(recycleBinTaskNumber - 1);
			recycleTaskComplete = true;
		}
	}
	
	void OnTriggerEnter(Collider col)
	{
		if(col.gameObject.name == "TrashBag (1)" || col.gameObject.name == "TrashBag" || col.gameObject.name == "TrashBag (2)" || col.gameObject.name == "TrashBag (3)" || col.gameObject.name == "TrashBag (4)" || col.gameObject.name == "TrashBag (5)" || col.gameObject.name == "TrashBag (6)" || col.gameObject.name == "TrashBag(Clone)")
		{
			if(startBinTask)
			{
				trashCount++;
				Destroy(col.gameObject);
			}
		}
		
		if(col.gameObject.name == "RecycleTrashBag(Clone)" || col.gameObject.name == "RecycleTrashBag")
		{
			if(startRecycleTask)
			{
				recycleBags++;
				Destroy(col.gameObject);
			}
		}
	}
}
