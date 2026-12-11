using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class DesktopFile : MonoBehaviour
{
	public enum FILETYPE {EXE, Folder};
	public FILETYPE FileType;
	[Space(5)]
	[Header("Exacutable")]
	public int targetLevelSceneIndex;
	public string fileName;
	public string bestTime;
	[Header("File")]
	GameObject openedFolder;
	[SerializeField] GameObject folderPrefab;
	public List<GameObject> contents = new List<GameObject>();
	
	void Start()
	{
		
	}
	
	public void Open()
	{
		switch(FileType)
		{
			case FILETYPE.EXE:
				Executable();
				break;
				
			case FILETYPE.Folder:
				OpenFolder();
				break;
				
			default:
				//File error
				break;
		}
	}
	
	public void SendClickData()
	{
		MainMenu.instance.FolderClick(this.gameObject);
	}
	
	void Executable()
	{
		GameManager.ManagerState = GameManager.MANAGERSTATE.InGame;
		SceneManager.LoadScene(targetLevelSceneIndex);
	}
	
	void OpenFolder()
	{
		if(openedFolder != null) return;
		else openedFolder = Instantiate(folderPrefab, MainMenu.instance.desktopUI.transform);
		AkSoundEngine.PostEvent("Ev_Menu_Open", GameObject.Find("Main Camera"));
		foreach (GameObject file in contents)
		{
			float bestTime = SaveManager.Instance.GetCurrentLevelSaveData(file.GetComponent<DesktopFile>().targetLevelSceneIndex).LevelTime;
			print($"test: {bestTime}");
			
			string bestTimeText = "Incomplete";
			if(bestTime > 0) bestTimeText = bestTime.ToString();
			openedFolder.GetComponent<DesktopFolder>().AddFile(file.GetComponent<DesktopFile>().fileName, file.GetComponent<DesktopFile>().FileType.ToString(), bestTimeText, file.GetComponent<DesktopFile>().targetLevelSceneIndex);
		}
	}
}
