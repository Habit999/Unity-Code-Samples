using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CircuitBreaker : MonoBehaviour
{
	[SerializeField] public static bool _isCircuitBreaking;
	
	[SerializeField] Transform slider;
	[SerializeField] [Range(0, 1)] float sliderValue;
	[Space(5)]
	[Tooltip("The amount of force applied when CB is used")]
	[SerializeField] float boostForce = 20f;
	[Tooltip("Max speed required to use the CB ability")]
	[SerializeField] float startSpeed = 30f;
	[Tooltip("This is the number of green bars in the CB slider")]
	[SerializeField] int numberOfBoostBars = 9;
	[Tooltip("This is how fast the bar will deplete when CB is activated")]
	[SerializeField] float cbUsage = 0.8f;
	[Tooltip("Amount of time before the player can use CB again")]
	[SerializeField] float cooldownTime = 3f;
	[Space(5)]
	[Tooltip("Makes it harder to strafe")]
	[SerializeField] [Range(0, 1)] float strafeDampener;
	[Tooltip("Makes it harder to turn")]
	[Range(0, 1)] public float turnDampener;
	
	
	PlayerMovement movementScript;
	Rigidbody playerRB;
	
	int maxBars;
	
	[SerializeField] bool canCB;
	bool cooldown;
	
	void Start()
	{
		maxBars = slider.childCount;
		
		movementScript = GetComponent<PlayerMovement>();
		playerRB = GetComponent<Rigidbody>();
		
		cooldown = false;
	}
	
	void Update()
	{
		UpdateSlider();
		
		if(Input.GetMouseButtonDown(Controls.mousePrimary) && canCB && !_isCircuitBreaking && !cooldown && movementScript.isGrounded)
		{
			_isCircuitBreaking = true;
			AkSoundEngine.PostEvent("Ev_Charge_Hit", GameObject.Find("Player"));
            AkSoundEngine.PostEvent("Ev_Charge_Done", GameObject.Find("Player"));
        }
		
		if(_isCircuitBreaking)
		{
			PlayerMovement._additionalForce += movementScript._playerBody.forward * boostForce;
			PlayerMovement._velocityDirection *= 1 - strafeDampener;
		}
	}
	
	void UpdateSlider()
	{
		foreach(Transform bar in slider)
		{
			bar.gameObject.SetActive(false);
		}
		
		float barCount = maxBars;
		if(_isCircuitBreaking)
		{
			sliderValue -= cbUsage * Time.deltaTime;
			barCount *= sliderValue;
			barCount = Mathf.Round(barCount);
			barCount = Mathf.Clamp(barCount, 0, maxBars);
			
			if(barCount <= maxBars - numberOfBoostBars)
			{
				_isCircuitBreaking = false;
				StartCoroutine(AbilityCooldown());
			}
		}
		else
		{
			sliderValue = playerRB.velocity.magnitude / startSpeed;
			barCount *= sliderValue;
			barCount = Mathf.Round(barCount);
			if(!cooldown) barCount = Mathf.Clamp(barCount, 0, maxBars);
			else barCount = Mathf.Clamp(barCount, 0, maxBars - numberOfBoostBars);
			if(barCount <= 0) return;
			if(playerRB.velocity.magnitude / startSpeed >= 0.7)
				canCB = true;
			else canCB = false;
			if (canCB) 
			{
				//AkSoundEngine.PostEvent("Ev_Charge_Ready", GameObject.Find("Player"));
			}
		}
		
		for(int i = 0; i < barCount; i++)
		{
			slider.GetChild(i).gameObject.SetActive(true);
		}
	}
	
	IEnumerator AbilityCooldown()
	{
		
		cooldown = true;
		yield return new WaitForSeconds(cooldownTime);
		cooldown = false;
	}
}
