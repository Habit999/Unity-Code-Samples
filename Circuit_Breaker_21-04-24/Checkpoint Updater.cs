using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckpointUpdater : MonoBehaviour
{
	[SerializeField] GameObject folder;
	[SerializeField] bool isFinishLine;
	
	public bool fileCollected;
	
	void Start()
	{
		fileCollected = false;
		transform.GetChild(0).gameObject.SetActive(false);
	}

	void Update()
	{
		if(fileCollected)
		{
			transform.GetChild(0).gameObject.SetActive(true);
		}
	}

	public void OnTriggerEnter(Collider col)
	{
		if (col.gameObject.CompareTag("Player") && fileCollected) 
		{ 
			if(isFinishLine) LevelManager.instance.LevelComplete();
			else CheckpointManager.UpdateRespawnPoint(gameObject.transform);
		}
	}
}
