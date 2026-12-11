using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallTrigger : MonoBehaviour
{
	public bool disabled;
	public GameObject wall;
	
	void Start()
	{
		wall.SetActive(false);
	}
	
	void Update()
	{
		if(wall.activeSelf && disabled) wall.SetActive(false);
	}
	
	void OnTriggerEnter(Collider col)
	{
		if(col.gameObject.tag == "Player" && !disabled)
		{
			wall.SetActive(true);
		}
	}
}
