using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class FinishScreen : MonoBehaviour
{
	[Header("Objects")]
	[SerializeField] TextMeshProUGUI timingDisplay;
	[SerializeField] TextMeshProUGUI outcomeDisplay;
	
	void OnEnable()
	{
		StaticElapsedTimer.StopStopwatch();
	}
	
	public void BackToMenu()
	{
		AkSoundEngine.PostEvent("Play_Main_Menu_Idea_3", GameObject.Find("MainCamera"));
		GameManager.ManagerState = GameManager.MANAGERSTATE.Menu;
		StaticElapsedTimer.StopStopwatch();
		StaticElapsedTimer.ResetStopwatch();
		SceneManager.LoadScene(0);
	}
	
	public void RestartLevel()
	{
		StaticElapsedTimer.StopStopwatch();
		StaticElapsedTimer.ResetStopwatch();
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
	}
}
