using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
//using UnityEditorInternal.Profiling.Memory.Experimental;
using UnityEngine;
using UnityEngine.ProBuilder.MeshOperations;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
	public enum MANAGERSTATE {Menu, InGame};
	public static MANAGERSTATE ManagerState = MANAGERSTATE.Menu;
	
	public static GameManager instance;
	
	[HideInInspector] public GameObject player;
	
	[HideInInspector] public bool introComplete;
	
	public bool HasCollectedFile = true;

    MANAGERSTATE lastMode;
	bool isPlayingMusic = false;
	
	public static void SafeCrash()
	{
		
		Application.Quit();
	}
	
	void Awake()
	{
		if(instance == null)
		{
			instance = this;
		}
		else Destroy(this.gameObject);
		
		DontDestroyOnLoad(this.gameObject);
	}

	private void Start()
	{
        introComplete = false;
	}

	private void Update()
	{
		FindPlayer();
		
		switch(ManagerState)
		{
			case MANAGERSTATE.Menu:
				MenuBehaviour();
                AudioController("MainMenu");
                lastMode = ManagerState;
                break;
				
			case MANAGERSTATE.InGame:
				InGameBehaviour();
                
                AudioController("Game Music");
                lastMode = ManagerState;
                break;
				
			default:
				print("Critical GameManager State Error");
				SafeCrash();
				break;
		}
	}
	
	void FindPlayer()
	{
		if(player == null) player = GameObject.FindWithTag("Player");
	}
	
	void MenuBehaviour()
	{
		
	}
	
	void InGameBehaviour()
	{
		StaticElapsedTimer.UpdateTimer();
	}
	
	public static int ReturnCurrentLevel()
	{
		string LevelName = SceneManager.GetActiveScene().name;
		//string LevelName = "Level 3";
		if (LevelName == "Tutorial Level")
		{
			return 1;
		}
		else if (LevelName == "Level 1 Scene")
		{
			return 2;
		}
		else { print("Level name not recognised"); return -1; }

	}

	//Added by Jack from Audio team to test WWise events and confirm WWise integration
	//In future, I may set up a separate audio prefab singleton which
	//can then manage audio / music volume across the game~~ talk to me if you have any thoughts
	private void AudioController(String audioAction)
	{
		print("you have activated:" + audioAction);
		if (audioAction != null) 
		{
            if(lastMode != ManagerState || !isPlayingMusic) 
			{
                if (audioAction == "MainMenu")
				{
					if (isPlayingMusic)
					{
                        AkSoundEngine.PostEvent("Play_Main_Menu_Idea_3", gameObject);
                    }
					else
					{
						AkSoundEngine.PostEvent("Ev_Computer_Jingle", gameObject);
					}
				}
				else
				{
					int rInt = UnityEngine.Random.Range(1, 5);
					switch (rInt)
					{
						case 1:
							AkSoundEngine.PostEvent("Ev_Play_ALS_Music", gameObject);
							break;
						case 2:
							AkSoundEngine.PostEvent("Ev_Play_JL_Music", gameObject);
							break;
						case 3:
							AkSoundEngine.PostEvent("Ev_Play_JP_Music", gameObject);
							break;
						case 4:
							AkSoundEngine.PostEvent("Ev_Play_JS_Music", gameObject);
							break;
					}
				}
				isPlayingMusic = true;

            }
		}

	}

}
