using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class dayProgression : MonoBehaviour
{
	[SerializeField] mainMenuButtons menuScript;
	[SerializeField] Animator sceneManagerAnimator;
	[SerializeField] TextMeshProUGUI loadScreenText;
	
	[SerializeField] float transitionBufferTime;
	
	[SerializeField] bool mainMenu;
	[SerializeField] bool endCredits;
	
	[SerializeField] int nextDayIndex;
	
	void Start()
	{
		transform.GetChild(0).gameObject.SetActive(false);
	}
	
	void Update()
	{
		if(Input.GetKey(KeyCode.LeftShift) && Input.GetKeyDown(KeyCode.Alpha5))
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
		}
	}
	
	IEnumerator FadeOutRoutine()
	{
		string screenMessage = "";
		if(endCredits)
		{
			screenMessage = "Thanks For Playing!";
		}
		else
		{
			screenMessage = $"Day : {nextDayIndex}";
		}
		loadScreenText.SetText(screenMessage);
		sceneManagerAnimator.SetTrigger("fadeOut");
		yield return new WaitForSeconds(transitionBufferTime);
		if(mainMenu && endCredits == false)
		{
			menuScript.TaskOnClickStart();
			sceneManagerAnimator.SetTrigger("fadeIn");
		}
		else if(mainMenu == false && endCredits)
		{
			SceneManager.LoadScene(0);
		}
		else
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
			sceneManagerAnimator.SetTrigger("fadeIn");
		}
	}
	
	public void FadeIn()
	{
		sceneManagerAnimator.SetBool("fadeOut", false);
	}
	
	public void nextDay()
	{
		StartCoroutine(FadeOutRoutine());
	}
}
