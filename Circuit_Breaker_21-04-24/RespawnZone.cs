using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnZone : MonoBehaviour
{
	void OnTriggerEnter(Collider col)
	{
		if (col.gameObject.CompareTag("Player"))
		{
			AkSoundEngine.PostEvent("Play_SFX_DEATH", GameObject.Find("Main Camera"));
			try
			{
				CheckpointManager.Respawn(col.gameObject);
			}
			catch (System.Exception)
			{

				print(col.gameObject.name);
			}
		}
	}
}
