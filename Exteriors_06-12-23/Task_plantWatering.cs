using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Task_plantWatering : MonoBehaviour
{
	[SerializeField] float timeToComplete;
	[HideInInspector] public bool taskComplete;
	[HideInInspector] public bool startWatering;
	
	GameObject plantCanvas;
	Slider waterSlider;
	
	float timer;
	
	void Start()
	{
		taskComplete = false;
		startWatering = false;
		timer = 0;
		
		plantCanvas = transform.GetChild(0).gameObject;
		waterSlider = plantCanvas.transform.GetChild(0).gameObject.GetComponent<Slider>();
		waterSlider.value = 0;
		plantCanvas.SetActive(false);
	}
	
	void Update()
	{
		if(startWatering && taskComplete == false)
		{
			Transform playerTransform = GameObject.FindWithTag("Player").transform;
			waterSlider.transform.rotation = Quaternion.LookRotation((playerTransform.position - transform.position).normalized, playerTransform.up);
			
			plantCanvas.SetActive(true);
			
			timer += 1 * Time.deltaTime;
			waterSlider.value = timer / timeToComplete;
			
			if(timer >= timeToComplete)
			{
				plantCanvas.SetActive(false);
				
				startWatering = false;
				taskComplete = true;
				GameObject.FindWithTag("Player").GetComponent<itemInteraction>().plantsWateredCount++;
			}
		}
		
		else if(startWatering == false)
		{
			plantCanvas.SetActive(false);
		}
	}
}
