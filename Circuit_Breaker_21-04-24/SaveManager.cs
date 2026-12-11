using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using static GameSaveData;
using Unity.VisualScripting;

public class SaveManager : MonoBehaviour
{
	//INCREASE THIS IF YOU MAKE ANY CHANGES TO THE DATA STORED IN THE SAVE FILE!
	//this exists to handle a rudimentary save data versioning system just in case the game tries to load old data and crashes
	private static int saveDataVersion = 3;

	//singleton declaration! You can probably ignore this as you probably know how it works.
	//TL;DR it makes sure only a single instance of itself can exist at any time.
	//declaring static variable to track it's own existance, as a static will be THE SAME ACROSS ALL INSTANCES OF THE CLASS
	//and then to make sure only it can set itself, it's a private, which means only functions inside of it can modify it
	private static SaveManager instance;
	//a static property that locates any versions of itself and creates an instance of itself attached to a placeholder gameobject if it doesn't
	public static SaveManager Instance
	{
		//gets the instance, if it exists
		get
		{
			//checks to see if instance class is set (which it won't be the first time)
			if (instance == null)
			{
				//as instance is not currently set, look for a SaveManager that already exists in the scene
				instance = FindObjectOfType<SaveManager>();
				//checks to see if instance class is set (which it won't if it doesn't exist in the scene, then this'll add it!)
				if (instance == null)
				{
					//create new gameobject called savemanagerSingletonObject
					GameObject saveManagerSingletonObject = new GameObject();
					//set instance (SaveManager class) to exist as a component of the new singleton object it just created
					instance = saveManagerSingletonObject.AddComponent<SaveManager>();
					//change the name of the object to SaveManager with "Singleton" on the end, just so you know where it came from
					saveManagerSingletonObject.name = typeof(SaveManager).ToString() + " (Singleton)";
					//set itself to not to get destroyed between scene loads
					DontDestroyOnLoad(saveManagerSingletonObject);
				}
			}
			//return the discovered SaveManager that exists, or the one attached to the Singleton it created.
			return instance;
		}
	}

	//variable to store the path of the save data
	private static string saveDataPath;

	private GameSaveData LoadedData;

	//this sets the save data path and handles singleton deduplication upon being active
	private void Awake()
	{
		Debug.Log("Save: Save Manager Initilizing...");
		//checks if instance is not empty AND it's not set to this one
		if (instance != null && instance != this)
		{
			Debug.Log("Save: Duplicate Save Manager detected, destroying.");
			//it's a duplicate if the above isn't true, so destroy it
			Destroy(gameObject);
			//we're done with this, so escape.
			return;
		}
		//set the instance to this, it'll only be used the first time.
		instance = this;
		Debug.Log("Save: Save Manager Initilized");
		/*application.persistent data path is in LocalLow, under "DefaultCompany" until changed in build
		can get to this quickly by pressing Windows + R then pasting %userprofile%\appdata\LocalLow
		tfw no env for AD\LL >:|
		the file is a JSON, but for some mild obfuscation I've given it the extension of .sav
		CBLD stands for Circuit Breaker Level Data... genius I know
		*/
		saveDataPath = Application.persistentDataPath + "/CBLD.sav";
		Debug.Log("Save: Data path set to: " + saveDataPath);
		DontDestroyOnLoad(this);
	}

	//checks if a save FILE exists - just the FILE itself, not any of the data. see "LoadSaveData".
	public bool SaveFileExists()
	{
		//debug info
		Debug.Log("Save: Searching for save data...");
		if (File.Exists(saveDataPath)) { Debug.Log("SaveSystem: Save data located!"); }
		else { Debug.Log("SaveSystem: Save data was not found!"); }

		//function built into "System.IO", returns true if a file exists at this path
		return File.Exists(saveDataPath);
	}

	//checks to see if the save file contains useful data
	public void LoadSaveData()
	{
		//check to see if a save file exists.
		if (SaveFileExists())
		{
			//placeholder to store the data as raw text
			Debug.Log("Save: Reading save data...");
			string jsonData = File.ReadAllText(saveDataPath);
			//tries to convert the stored JSON data into as the struct
			Debug.Log("Save: Analysing save data...");
			try
			{
				LoadedData = JsonUtility.FromJson<GameSaveData>(jsonData);
				if (LoadedData.SaveVersion != saveDataVersion)
				{
					throw new System.Exception("The loaded save data version does not match the current version!");
				}
			}
			catch (System.Exception systemErrorMessage)
			{
				Debug.Log("Save: Ran into a problem with the data: " + systemErrorMessage);
				//put handler code here for save file converter one day?
				if (systemErrorMessage.ToString() == "The loaded save data version does not match the current version!")
				{
					Debug.Log("Save: OVERWRITING OLD VERSION SAVE FILE WITH LATER VERSION SAVE DATA!");
					LoadedData.SaveVersion = saveDataVersion;
					SaveData(LoadedData);
				}
				else
				{
					Debug.Log("Save: SAVE CORRUPTED, MAKING A NEW ONE FRESH");
					File.Delete(saveDataPath);
					CreateNewSaveFile();
					LoadSaveData();
				}
			}
		}
		//there's no save data, better make it!
		else
		{
			CreateNewSaveFile();
			LoadSaveData();
		}

	}

	//method to create new save file
	public void CreateNewSaveFile()
	{
		//double check to make sure that a save file doesn't already exist
		if (!SaveFileExists())
		{
			Debug.Log("Save: No save file found, creating new save file!");
			//create new instance of save data
			GameSaveData defaultSaveData = new GameSaveData();
			//setting default values
			defaultSaveData.SaveVersion = saveDataVersion;
			defaultSaveData.LevelSaveDataList = new List<LevelSaveData>();
			//Write the file
			SaveData(defaultSaveData);
		}
	}

	//method to write currently loaded data to disk
	public void SaveData(GameSaveData dataToBeSaved)
	{
		LoadedData = dataToBeSaved;
		Debug.Log("Save: Writing save data to file.");
		//basically save whatever is in LoadedData, because that's what stores the live save data.
		string jsonData = JsonUtility.ToJson(dataToBeSaved);
		File.WriteAllText(saveDataPath, jsonData);
	}

	//method to grab the Level Save Data for a particular level, probably the most used function.
	public LevelSaveData GetCurrentLevelSaveData(int currentLevelNumber)
	{

		//declaring return varibale to be filled by loaded data or set to default and checked against 
		LevelSaveData currentLevelData = null;

		//check to see if we've already loaded the save file or not.
		if (LoadedData == null)
		{
			LoadSaveData();
		}
		//checking save file to see if there's data for a particular level
		Debug.Log("Save: Checking save data exists for level " + currentLevelNumber);
		//check to see if there's any level data saved at all
		if (LoadedData.LevelSaveDataList != null)
		{
			//checking save file to see if there's data for a particular level
			foreach (LevelSaveData l in LoadedData.LevelSaveDataList)
			{
				//found it
				if (l.LevelNumber == currentLevelNumber)
				{
					Debug.Log("Save: Found data for level " + currentLevelNumber + "!");
					//set return data to this
					currentLevelData = l;
					break;
				}
			}
		}
		//if the above didn't manage to find any data for that level
		if (currentLevelData == null)
		{
			Debug.Log("Save: Data for level " + currentLevelNumber + " not found, setting default values.");
			//default values for level stats below
			currentLevelData = new LevelSaveData();
			currentLevelData.LevelNumber = currentLevelNumber;
			currentLevelData.LevelAttempted = false;
			currentLevelData.LevelTime = -1;
			//add it to the live save data file
			if (LoadedData.LevelSaveDataList == null)
			{
				LoadedData.LevelSaveDataList = new List<LevelSaveData>(); // { currentLevelData };
			}
			LoadedData.LevelSaveDataList.Add(currentLevelData);
			//just to be on the safe side, write this to the save data. might be somewhere better to do this.
			SaveData(LoadedData);
		}
		return currentLevelData;
	}

	//method to set Level Save Data, includes check for faster / slower
	public void SetCurrentLevelSaveData(LevelSaveData dataToBeSaved)
	{
		//check save file loaded
		if (LoadedData == null)
		{
			LoadSaveData();
		}
		//check to see if save data for that level currently exists
		Debug.Log("Save: Checking to see if save data for that level exists.");

		LevelSaveData currentlyStoredLevelData = GetCurrentLevelSaveData(dataToBeSaved.LevelNumber);

		if (currentlyStoredLevelData.LevelTime > dataToBeSaved.LevelTime)
		{
			LoadedData.LevelSaveDataList.Remove(currentlyStoredLevelData);
			LoadedData.LevelSaveDataList.Add(dataToBeSaved);
			SaveData(LoadedData);
		}
		
		print(dataToBeSaved.LevelTime);
	}

}