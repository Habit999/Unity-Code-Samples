using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class doorCTRL : MonoBehaviour
{
	[SerializeField]
	[Range(-360, 360)] float maxOpenAngle;
	
	[SerializeField] float openSpeed;
	public bool Open;
	
	[SerializeField] List<AudioClip> doorSounds = new List<AudioClip>();
	
	bool audioTrigger;
	
	Quaternion closedAngle;
	float targetRotation;

	void Start()
	{
		Open = false;
		closedAngle = transform.rotation;
		audioTrigger = false;
	}

	void Update()
	{
		if(audioTrigger != Open)
		{
			AudioSource doorAudioSource = gameObject.GetComponent<AudioSource>();
			doorAudioSource.clip = doorSounds[Random.Range(0, doorSounds.Count)];
			doorAudioSource.Play();
		}
		
		if(Open)
		{
			targetRotation = maxOpenAngle - transform.rotation.y;
			transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(transform.rotation.x, targetRotation, transform.rotation.z), openSpeed * Time.deltaTime);
			audioTrigger = Open;
		}

		else if(Open == false)
		{
			targetRotation = closedAngle.eulerAngles.y - transform.rotation.y;
			transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(transform.rotation.x, targetRotation, transform.rotation.z), openSpeed * Time.deltaTime);
			audioTrigger = Open;
		}
	}
}
