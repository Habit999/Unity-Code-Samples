using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class mainMenuButtons : MonoBehaviour
{
	public Camera MainCamera;
	public Camera MainMenuCamera;
	public GameObject Player;
	public GameObject optionsSettings;
	public GameObject mainFunctions;
	public Button startButton;
	[SerializeField] public GameObject Inventory;
	[SerializeField] GameObject taskListGUI;
	[SerializeField] GameObject throwBar;

	private Vector3 FreezePosition = Vector3.zero;
	
	void Start()
	{
		throwBar.SetActive(false);
		Player.SetActive(false);
		Cursor.visible = true;
		Cursor.lockState = CursorLockMode.None;
		Inventory.SetActive(false);
		taskListGUI.SetActive(false);
	}

	public void TaskOnClickStart()
	{
		Player.SetActive(true);
		
		Inventory.SetActive(true);
		taskListGUI.SetActive(true);
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		MainMenuCamera.gameObject.SetActive(false);
		gameObject.SetActive(false);
	}
	
	public void TaskOnClickQuit()
    {
        Application.Quit();
    }

    public void TaskOnClickOptions()
    {
        LeanTween.moveLocal(mainFunctions, new Vector3(30, -500, 0), 1).setEase(LeanTweenType.easeInOutCubic);
        LeanTween.moveLocal(optionsSettings, new Vector3(-10, 0, 0), 1).setDelay(0.5f).setEase(LeanTweenType.easeInOutCubic);
    }

    public void TaskOnClickBack()
    {
        LeanTween.moveLocal(optionsSettings, new Vector3(550, 0, 0), 1).setEase(LeanTweenType.easeInOutCubic);
        LeanTween.moveLocal(mainFunctions, new Vector3(-950, -500, 0), 1).setDelay(0.5f).setEase(LeanTweenType.easeInOutCubic);
    }

}

