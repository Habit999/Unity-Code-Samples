using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LevelManager : MonoBehaviour
{
	public static LevelManager instance;
	
	[HideInInspector] public GameObject playerObject;
	
	public TextMeshProUGUI levelTimerText;
	[SerializeField] TextMeshProUGUI timesText;
	[SerializeField] TextMeshProUGUI outcomeText;
	
	void Awake()
	{
		if(instance == null) instance = this;
		else Destroy(this.gameObject);
	}
	
	void Start()
	{
		StaticElapsedTimer.Initialize(levelTimerText);
		StaticElapsedTimer.StartStopwatch();
		
		Time.timeScale = 1;
	}
	
	void Update()
	{
		if(playerObject == null) 
			playerObject = GameObject.FindWithTag("Player");
		
		if(Input.GetKeyDown(Controls.BackKey))
		{
			//float GetTime = StaticElapsedTimer.StopStopwatch();
			//GameManager.instance.StoreTime(GetTime);
			//StaticElapsedTimer.ResetStopwatch();
			PauseGame();
		}
	}
	
	public void LevelComplete()
	{
		float finishTime = StaticElapsedTimer.StopStopwatch();
		float currentBest = SaveManager.Instance.GetCurrentLevelSaveData(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex).LevelTime;
		if(currentBest != -1 && finishTime < currentBest)
		{
			outcomeText.SetText("New Best!");
			timesText.SetText($"Best Time: {finishTime}\n\nCurrent Run: {finishTime}");
		}
		else if(currentBest != -1 && finishTime >= currentBest)
		{
			outcomeText.SetText("Level Complete");
			timesText.SetText($"Best Time: {currentBest}\n\nCurrent Run: {finishTime}");
		}
		else
		{
			outcomeText.SetText("Level Complete");
			timesText.SetText($"Best Time: None\n\nCurrent Run: {finishTime}");
		}
		
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
		
		transform.GetChild(0).gameObject.SetActive(true);
		playerObject.SetActive(false);
		
		// Saving Data
		LevelSaveData NewSaveData = new LevelSaveData { LevelAttempted = true, LevelNumber = GameManager.ReturnCurrentLevel(), LevelTime = finishTime };
		SaveManager.Instance.SetCurrentLevelSaveData(NewSaveData);
		/*LevelSaveData saveData = new LevelSaveData();
		saveData.LevelNumber = GameManager.ReturnCurrentLevel();
		saveData.LevelTime = currentBest;
		SaveManager.Instance.SetCurrentLevelSaveData(saveData);
		GameManager.instance.UpdateScores();*/
	}
	
	void PauseGame()
	{
		Time.timeScale = 0;
		playerObject.GetComponent<PlayerCamera>().enabled = false;
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
		transform.GetChild(1).gameObject.SetActive(true);
	}
	
	public void ResumeGame()
	{
		Time.timeScale = 1;
		playerObject.GetComponent<PlayerCamera>().enabled = true;
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		transform.GetChild(1).gameObject.SetActive(false);
	}
	
	//Pauses game if the player tabs out
	void OnApplicationFocus(bool appOpen)
	{
		if(!appOpen) PauseGame();
	}
}
