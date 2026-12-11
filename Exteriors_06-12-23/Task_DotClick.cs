using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Task_DotClick : MonoBehaviour
{
	[SerializeField] int taskNumber;
	[Space(5)]
	[SerializeField] GameObject playArea;
	[SerializeField] int clicksToComplete;
	[SerializeField] float qteWindowTime;
	[SerializeField] float dotFrequancy;
	[Space(5)]
	[SerializeField] GameObject taskCanvas;
	[SerializeField] GameObject playerCrosshair;
	[SerializeField] GameObject playerCamera;
	[SerializeField] GameObject Inventory;
	[SerializeField] escMenu escMenu;
	
	[HideInInspector] public bool taskComplete;
	
	public bool startTask;
	
	List<GameObject> dots = new List<GameObject>();
	IEnumerator taskCoroutine;
	
	int clickCount;
	int randomDot;
	
	float qteTimer;
	
	bool qteWindow;
	bool waitForReset;
	
	void Start()
	{
		startTask = false;
		qteWindow = false;
		waitForReset = false;
		taskComplete = false;
		
		clickCount = 0;
		
		foreach(Transform dot in playArea.transform)
		{
			dots.Add(dot.gameObject);
			dot.gameObject.SetActive(false);
		}
		
		taskCanvas.transform.GetChild(0).gameObject.SetActive(true);
		taskCanvas.transform.GetChild(1).gameObject.SetActive(false);
	}
	
	void Update()
	{
		if(startTask)
		{
			playerCamera.transform.position = transform.GetChild(0).position;
			playerCamera.transform.rotation = transform.GetChild(0).rotation;
		}
		
		if(startTask && waitForReset == false && taskComplete == false)
		{
			print(1);
			taskCanvas.transform.GetChild(0).gameObject.SetActive(false);
			taskCanvas.transform.GetChild(1).gameObject.SetActive(true);
			playerCrosshair.SetActive(false);
			Inventory.SetActive(false);
			escMenu.gameObject.SetActive(false);
			
			qteTimer = qteWindowTime;
			
			randomDot = Random.Range(0, dots.Count);
			taskCoroutine = QTE(randomDot);
			StartCoroutine(taskCoroutine);
			waitForReset = true;
		}
		
		if(qteWindow && startTask && taskComplete == false)
		{
			if(Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out RaycastHit hit, 15))
			{
				print(3);
				qteTimer -= 1 * Time.deltaTime;
				if(qteTimer <= 0)
				{
					print(2);
					playArea.transform.GetChild(randomDot).gameObject.SetActive(false);
					StopCoroutine(taskCoroutine);
					waitForReset = false;
					qteWindow = false;
				}
				
				if(Input.GetMouseButtonDown(0) && hit.collider.gameObject.tag == "dot")
				{
					print(2);
					hit.collider.gameObject.SetActive(false);
					qteWindow = false;
				}
				else if(Input.GetMouseButtonDown(0) && hit.collider.gameObject.tag != "dot")
				{
					print(3);
					playArea.transform.GetChild(randomDot).gameObject.SetActive(false);
					StopCoroutine(taskCoroutine);
					waitForReset = false;
					qteWindow = false;
				}
			}
		}
		
		if(clickCount >= clicksToComplete && taskComplete == false)
		{
			GameObject.Find("SceneManager").GetComponent<taskManager>().taskComplete(taskNumber - 1);
			taskComplete = true;
			escMenu.gameObject.SetActive(true);
		}
	}
	
	IEnumerator QTE(int randomIndex)
	{
		qteWindow = true;
		dots[randomIndex].SetActive(true);
		yield return new WaitWhile(() => qteWindow);
		clickCount++;
		yield return new WaitForSeconds(dotFrequancy);
		waitForReset = false;
	}
	
	public void ResetTask()
	{
		StopCoroutine(taskCoroutine);
		startTask = false;
		qteWindow = false;
		waitForReset = false;
		
		foreach(GameObject dot in dots)
		{
			dot.SetActive(false);
		}
		
		if(taskComplete == false)
		{
			taskCanvas.transform.GetChild(0).gameObject.SetActive(true);
		}
		taskCanvas.transform.GetChild(1).gameObject.SetActive(false);
		playerCrosshair.SetActive(true);
		Inventory.SetActive(true);
		escMenu.gameObject.SetActive(true);
		
		
	}
}
