using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Video;

/// <summary>
/// Controls main menu into and desktop functionality
/// </summary>

public class MainMenu : MonoBehaviour
{
	public static MainMenu instance;
		
	[SerializeField] float doubleClickTime;
	[Header("References")]
	public GameObject desktopUI;
	[SerializeField] GameObject desktopBackground;
	[SerializeField] GameObject fileGrid;
	[SerializeField] VideoPlayer videoPlayer;
	//[SerializeField] TMP_Text fileInfoPanelText;

	IEnumerator doubleClickRoutine;
	
	GameObject selectedFile;
	Vector3 selectedFileOrigin;
	Vector3 mouseDownPosition;
	
	bool canDoubleClick;
	bool drag;
	
	bool leftMouseDown;

	//Insert Audio variables here
	
	public void QuitGame()
	{
		//Save if needed
		Application.Quit();
	}
	
	void Awake()
	{
		if(instance == null || instance == this) instance = this;
		else Destroy(this.gameObject);
		
		MenuInput.OnLeftMouseDownEvent += LeftMouseDown;
		MenuInput.OnLeftMouseUpEvent += LeftMouseUp;
		
		selectedFile = null;
		
		canDoubleClick = false;
		drag = false;
		
		leftMouseDown = false;
		
		desktopBackground.SetActive(false);
		desktopUI.SetActive(false);
		fileGrid.SetActive(false);
		
		if(!GameManager.instance.introComplete) StartCoroutine(DesktopLoadingTime());
		else DesktopLoaded();
	}
	
	void OnDestroy()
	{
		MenuInput.OnLeftMouseDownEvent -= LeftMouseDown;
		MenuInput.OnLeftMouseUpEvent -= LeftMouseUp;
	}
	
	void Update()
	{
		CheckMouseDrag();
		
		#if UNITY_EDITOR
		if(Input.GetKeyDown(KeyCode.Space)) DesktopLoaded();
		#endif
	}
	
	void DesktopLoaded()
	{
		GameManager.instance.introComplete = true;
		videoPlayer.gameObject.SetActive(false);
		desktopBackground.SetActive(true);
		desktopUI.SetActive(true);
		fileGrid.SetActive(true);
	}
	
	IEnumerator DesktopLoadingTime()
	{
		yield return new WaitForSeconds((float) videoPlayer.clip.length);
		DesktopLoaded();
	}
	
	#region Mouse Controls
	public void FolderClick(GameObject file)
	{
		if(canDoubleClick) file.GetComponent<DesktopFile>().Open();
		else StartCoroutine(CheckDoubleClick());
	}
	
	void CheckMouseDrag()
	{
		//Start file drag
		if(leftMouseDown && selectedFile != null && !drag)
		{
			Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
			if(Physics.Raycast(mouseRay.origin, mouseRay.direction, out RaycastHit hit, 200))
			{
				if(Vector3.Distance(mouseDownPosition, hit.point) > 0.3f)
				{
					drag = true;
					if(selectedFile.GetComponent<MeshCollider>().enabled)
					{
						selectedFile.GetComponent<MeshCollider>().enabled = false;
					}
				}
			}
		}
		
		//Drag
		if(drag)
		{
			Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
			if(Physics.Raycast(mouseRay.origin, mouseRay.direction, out RaycastHit hit, 200))
			{
				Vector3 offset = new Vector3(0, 0, -1);
				if(Input.mousePosition.x > Screen.width / 2)
					offset += new Vector3((-(Input.mousePosition.x - (Screen.width / 2)) / Screen.width), 0, 0);
				else
					offset += new Vector3(((Screen.width / 2) - Input.mousePosition.x) / Screen.width, 0, 0);
					
				if(Input.mousePosition.y > Screen.height / 2)
					offset += new Vector3(0, (-(Input.mousePosition.y - (Screen.height / 2)) / Screen.height), 0);
				else
					offset += new Vector3(0, ((Screen.height / 2) - Input.mousePosition.y) / Screen.height, 0);
					
				selectedFile.transform.position = hit.point + (offset * 0.5f);
			}
		}
		else
		{
			if(selectedFile != null && !selectedFile.GetComponent<MeshCollider>().enabled)
			{
				selectedFile.GetComponent<MeshCollider>().enabled = true;
			}
		}
	}
	
	IEnumerator CheckDoubleClick()
	{
		canDoubleClick = true;
		yield return new WaitForSeconds(doubleClickTime);
		canDoubleClick = false;
	}
	
	void LeftMouseDown()
	{
		if(!GameManager.instance.introComplete) return;
		
		print("Left Click Down");
		AkSoundEngine.PostEvent("Ev_Menu_Selection", GameObject.Find("Main Camera")); //mouse click sound
		Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
		if(Physics.Raycast(mouseRay.origin, mouseRay.direction, out RaycastHit hit, 200))
		{
			if(hit.collider.gameObject.tag == "DesktopSpot" && hit.collider.transform.childCount > 0)
			{
				if(selectedFile == null)
				{
					selectedFile = hit.collider.gameObject;
					selectedFile.GetComponent<Renderer>().enabled = true;
					mouseDownPosition = hit.point;
					selectedFileOrigin = selectedFile.transform.position;
                    AkSoundEngine.PostEvent("Ev_Menu_Highlight", GameObject.Find("Main Camera")); //mouse highlight sound
                }
				else if(hit.collider.gameObject != selectedFile)
				{
                    AkSoundEngine.PostEvent("Ev_Menu_Highlight", GameObject.Find("Main Camera"));
                    selectedFile.GetComponent<Renderer>().enabled = false;
					selectedFile = hit.collider.gameObject;
					selectedFile.GetComponent<Renderer>().enabled = true;
					mouseDownPosition = hit.point;
					selectedFileOrigin = selectedFile.transform.position;
				}
				
				if(!canDoubleClick)
				{
					doubleClickRoutine = CheckDoubleClick();
					StartCoroutine(doubleClickRoutine);
				}
				else
				{
					canDoubleClick = false;
					StopCoroutine(doubleClickRoutine);
					selectedFile.transform.GetChild(0).gameObject.GetComponent<DesktopFile>().Open();
				}
			}
			else
			{
				if(selectedFile != null)
				{
					selectedFile.GetComponent<Renderer>().enabled = false;
					selectedFile = null;
				}
			}
		}
		
		leftMouseDown = true;
	}
	
	void LeftMouseUp()
	{
		if(!GameManager.instance.introComplete) return;
		
		print("Left Click Up");
		
		leftMouseDown = false;
		
		if(drag)
		{
			Ray dropPointRay = Camera.main.ScreenPointToRay(Input.mousePosition);
			if(Physics.Raycast(dropPointRay.origin, dropPointRay.direction, out RaycastHit hit, 200))
			{
				if(hit.collider.gameObject.tag == "DesktopSpot" && hit.collider.gameObject != null && hit.collider.gameObject != selectedFile)
				{
					selectedFile.GetComponent<Renderer>().enabled = false;
					selectedFile.transform.GetChild(0).position = hit.collider.transform.position;
					selectedFile.transform.GetChild(0).parent = hit.collider.transform;
					if(!selectedFile.GetComponent<MeshCollider>().enabled)
					{
						selectedFile.GetComponent<MeshCollider>().enabled = true;
					}
					selectedFile.transform.position = selectedFileOrigin;
					
					selectedFile = hit.collider.gameObject;
					selectedFile.GetComponent<Renderer>().enabled = true;
					selectedFileOrigin = selectedFile.transform.position;
				}
				else
				{
					selectedFile.transform.position = selectedFileOrigin;
                    AkSoundEngine.PostEvent("Ev_Menu_Highlight", GameObject.Find("Main Camera")); //mouse click sound
                }
			}
			drag = false;
		}
	}
	#endregion

	/*
	public void UpdateInfoPanel(int selectedLevel)
	{
		LevelSaveData LSD = SaveManager.Instance.GetCurrentLevelSaveData(selectedLevel);
		string texttoenter = $"Level Number: {LSD.LevelNumber}<br>Level Time: {LSD.LevelTime}<br>Level Attempted: {LSD.LevelAttempted}";
		fileInfoPanelText.text = texttoenter;
	}*/
}
