using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class footstepAudioManager : MonoBehaviour
{
	[SerializeField] bool Grass;
	[SerializeField] bool Wood;
	
	[SerializeField] List<AudioClip> GrassStepSounds = new List<AudioClip>();
	[SerializeField] List<AudioClip> WoodStepSounds = new List<AudioClip>();
	
	AudioSource playerAudio;
	
	bool routineRunning;
	
	void Start()
	{
		routineRunning = false;
		
		playerAudio = GameObject.FindWithTag("Player").transform.GetChild(1).gameObject.GetComponent<AudioSource>();
	}
	
	public void triggerAudioQueue()
	{
		if(routineRunning == false)
		{
			StartCoroutine(delayStep());
		}
	}
	
	public void cutAudioQueue()
	{
		if(routineRunning)
		{
			StopCoroutine(delayStep());
			routineRunning = false;
		}
	}
	
	IEnumerator delayStep()
	{
		routineRunning = true;
		if(Grass)
		{
			int randomStep = Random.Range(0, GrassStepSounds.Count);
			playerAudio.clip = GrassStepSounds[randomStep];
			playerAudio.Play();
		}
		else if(Wood)
		{
			int randomStep = Random.Range(0, WoodStepSounds.Count);
			playerAudio.clip = WoodStepSounds[randomStep];
			playerAudio.Play();
		}
		
		float waitTime = 0.5f;
		if(Input.GetKey(KeyCode.LeftShift))
		{
			waitTime *= 0.8f;
		}
		yield return new WaitForSeconds(waitTime);
		routineRunning = false;
	}
}
