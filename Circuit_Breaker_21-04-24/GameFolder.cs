using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameFolder : MonoBehaviour
{
	[SerializeField] GameObject finishLine;
	[SerializeField] float floatSpeed = 0.8f;
	[SerializeField] [Range(0, 2)] float floatMagnitude = 0.2f;
	
	Transform fileModel;
	
	bool up;
	
	void Start()
	{
		fileModel = transform.GetChild(0);
		
		up = false;
	}
	
	void Update()
	{
		FloatModel();
	}
	
	void FloatModel()
	{
		if(fileModel.localPosition.y >= 1 * floatMagnitude)
			up = false;
		else if(fileModel.localPosition.y <= -1 * floatMagnitude)
			up = true;
		
		if(up) fileModel.position += new Vector3(0, 1, 0) * floatSpeed * Time.deltaTime;
		else fileModel.position -= new Vector3(0, 1, 0) * floatSpeed * Time.deltaTime;
	}
	
	void OnTriggerEnter(Collider col)
	{
		if(col.gameObject.tag == "Player")
		{
			AkSoundEngine.PostEvent("Play_SFX_FILE_COLLECT", GameObject.Find("Main Camera"));
			AkSoundEngine.SetState("StateGroup_Level_Section", "State_After_Pickup");
			Firewall.instance.gameObject.SetActive(true);
			finishLine.GetComponent<CheckpointUpdater>().fileCollected = true;
			CheckpointManager.UpdateRespawnPoint(gameObject.transform);
			gameObject.SetActive(false);
		}
	}
}
