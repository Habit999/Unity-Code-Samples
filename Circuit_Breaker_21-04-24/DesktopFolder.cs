using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DesktopFolder : MonoBehaviour
{
	List<GameObject> filesInFolder = new List<GameObject>();
	
	[Header("References")]
	[SerializeField] GameObject folderButtonPrefab;
	[SerializeField] Transform fileListContents;
	
	public void CloseFolder()
	{
        AkSoundEngine.PostEvent("Ev_Menu_Close", GameObject.Find("Main Camera"));
        Destroy(this.gameObject);
	}
	
	public void AddFile(string name, string type, string bestTime, int targetLevel)
	{
		GameObject newFile = Instantiate(folderButtonPrefab, fileListContents);
		newFile.transform.parent = fileListContents;
		filesInFolder.Add(newFile);
		
		newFile.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().SetText(name);
		newFile.transform.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().SetText(type);
		newFile.transform.GetChild(2).gameObject.GetComponent<TextMeshProUGUI>().SetText(bestTime);
		
		newFile.GetComponent<DesktopFile>().fileName = name;
		newFile.GetComponent<DesktopFile>().targetLevelSceneIndex = targetLevel;
		newFile.GetComponent<DesktopFile>().bestTime = bestTime;
	}
	
	public void RemoveFile(GameObject file)
	{
		filesInFolder.Remove(file);
		Destroy(file);
	}
	
	void RemoveAllFiles()
	{
		foreach(GameObject file in filesInFolder)
		{
			filesInFolder.Remove(file);
			Destroy(file);
		}
	}
}
