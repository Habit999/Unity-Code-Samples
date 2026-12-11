using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class playerMessage : MonoBehaviour
{
	[SerializeField] TextMeshProUGUI messageUI;
	[SerializeField] string message;
	[SerializeField] float fadeBufferTime;
	[SerializeField] float fadeSpeed;
	[SerializeField] bool instantFade;
	public bool isTrigger;
	[Space(5)]
	[SerializeField] Color playerMessageColor;
	
	bool fadeIn;
	bool fadeInDone;
	bool fadeOut;
	
	public bool canFade;
	
	void Start()
	{
		fadeIn = false;
		fadeInDone = false;
		fadeOut = false;
		
		playerMessageColor.a = 0;
		messageUI.color = playerMessageColor;
	}
	
	void Update()
	{	
		if(fadeIn && playerMessageColor.a < 1 && fadeOut == false)
		{
			canFade = false;
			playerMessageColor.a += fadeSpeed * Time.deltaTime;
			messageUI.color = playerMessageColor;
			if(playerMessageColor.a >= 1)
			{
				fadeInDone = true;
				print(1);
			}
		}
		
		if(fadeOut && playerMessageColor.a > 0)
		{
			playerMessageColor.a -= fadeSpeed * Time.deltaTime;
			messageUI.color = playerMessageColor;
			if(playerMessageColor.a <= 0)
			{
				canFade = true;
				fadeIn = false;
				fadeInDone = false;
				fadeOut = false;
			}
		}
	}
	
	IEnumerator fadePlayerMessage()
	{
		messageUI.SetText(message);
		fadeIn = true;
		yield return new WaitWhile(() => fadeIn == true && fadeInDone == false);
		print("fade");
		if(instantFade)
		{
			yield return new WaitForSeconds(fadeBufferTime);
		}
		else
		{
			yield return new WaitWhile(() => canFade == false);
		}
		fadeOut = true;
	}
	
	public bool newMessage()
	{
		if(canFade)
		{
			StartCoroutine(fadePlayerMessage());
			return true;
		}
		else
		{
			return false;
		}
	}
	
	void OnTriggerEnter(Collider col)
	{
		if(col.gameObject.tag == "PlayerBody" && isTrigger)
		{
			if(newMessage())
			{
				GetComponent<BoxCollider>().enabled = false;
			}
		}
	}
}
