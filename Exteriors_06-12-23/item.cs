using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class item : MonoBehaviour
{
	[SerializeField] public Texture inventoryImage;
	[SerializeField] public List<Collider> itemColliders = new List<Collider>();
	[Header("Audio")]
	[SerializeField] AudioClip dropSound;
	[SerializeField] AudioClip pickupSound;
	
	AudioSource itemAudioSource;
	
	bool thrown;
	
	void Start()
	{
		itemAudioSource = gameObject.GetComponent<AudioSource>();
		itemAudioSource.clip = pickupSound;
		thrown = true;
	}
	
	public void toggleCollidersOff()
	{
		for(int i = 0; itemColliders.Count > i; i++)
		{
			itemColliders[i].enabled = false;
		}
		if(pickupSound != null)
		{
			thrown = false;
			itemAudioSource.clip = pickupSound;
			itemAudioSource.Play();
		}
	}
	
	public void toggleCollidersOn()
	{
		for(int i = 0; itemColliders.Count > i; i++)
		{
			itemColliders[i].enabled = true;
		}
	}
	
	void OnCollisionEnter()
	{
		if(pickupSound != null && thrown == false)
		{
			thrown = true;
			itemAudioSource.clip = dropSound;
			itemAudioSource.Play();
		}
	}
}
