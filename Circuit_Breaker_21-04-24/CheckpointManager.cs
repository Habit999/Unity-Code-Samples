using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
	public static GameObject folder;
	[SerializeField] GameObject _folder;
	[SerializeField]  private Transform startPoint;
	private static Transform currentCheckpointTransform = null;

	public void Start()
	{
		currentCheckpointTransform = startPoint;
		folder = _folder;
	}

	public static void UpdateRespawnPoint(Transform newRespawnTransform) 
	{
		currentCheckpointTransform = newRespawnTransform;
	}

	public static void Respawn(GameObject Player)
	{
		Player.transform.SetPositionAndRotation(currentCheckpointTransform.position, Quaternion.identity);
		Player.GetComponent<PlayerMovement>()._hasRecentlyRespawned = true;
		Firewall.instance.ResetWall();
		if(folder.activeSelf == false)
		{
			folder.SetActive(true);
		}
		//Add timer reset
	}
}
