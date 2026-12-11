using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class BedTransition : MonoBehaviour
{
	[SerializeField] mainMenuButtons menuScript;
	[SerializeField] Animator sceneManagerAnimator;
	[SerializeField] TextMeshProUGUI loadScreenText;
	
	[SerializeField] float transitionBufferTime;
	[SerializeField] int nextDayIndex;
	
	IEnumerator FadeOutRoutine()
	{
		loadScreenText.SetText($"Day : {nextDayIndex}");
		sceneManagerAnimator.SetTrigger("fadeOut");
		yield return new WaitForSeconds(transitionBufferTime);
		sceneManagerAnimator.SetTrigger("fadeIn");
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
	}
	
	public void nextDay()
	{
		StartCoroutine(FadeOutRoutine());
	}
}
