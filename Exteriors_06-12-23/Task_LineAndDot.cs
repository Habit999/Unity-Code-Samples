using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Task_LineAndDot : MonoBehaviour
{
	[SerializeField] taskManager sceneManager;
	[SerializeField] int taskNumber;
	[Space(5)]
	[SerializeField] Transform pointer;
	[SerializeField] GameObject mouseButtonIcons;
	public GameObject escapeMessage;
	public GameObject taskIcon;
	[SerializeField] escMenu escMenu;
	[Space(5)]
	[SerializeField] float pointerSpeed;
	
	List<Transform> path = new List<Transform>();
	List<Transform> qtePoints = new List<Transform>();
	
	int pathCount;
	int pointCount;
	int randomMouseButton;
	
	[SerializeField] float minNodeDistance;
	
	bool taskStarted;
	bool movePointer;
	bool firstQTE;
	bool mouseInRange;
	bool mouseDown;
	[HideInInspector] public bool taskComplete;
	
	void Start()
	{
		pathCount = 1;
		pointCount = 1;
		
		taskStarted = false;
		movePointer = false;
		mouseDown = false;
		taskComplete = false;
		escapeMessage.SetActive(false);
		
		foreach(Transform pathPos in transform)
		{
			if(pathPos.gameObject.tag == "point")
			{
				path.Add(pathPos);
				qtePoints.Add(pathPos);
			}
			if(pathPos.gameObject.tag == "dot")
			{
				path.Add(pathPos);
			}
		}
	}
	
	void Update()
	{
		if(pathCount >= path.Count && taskComplete == false)
		{
			taskStarted = false;
			movePointer = false;
			mouseButtonIcons.transform.GetChild(pointCount - 1).GetChild(randomMouseButton).gameObject.SetActive(false);
			
			taskComplete = true;
            //escMenu.gameObject.SetActive(true);
            sceneManager.taskComplete(taskNumber - 1);
		}
		
		if(Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out RaycastHit hit, 30, LayerMask.GetMask("TaskPointer")))
		{
			if(hit.collider.gameObject.tag == "pointer")
			{
				mouseInRange = true;
			}
			else
			{
				mouseInRange = false;
			}
		}
		
		if(Input.GetKeyDown(KeyCode.Space) && taskStarted == false)
		{
			StartTask();
		}
		if(taskStarted)
		{
			if(Input.GetMouseButtonDown(randomMouseButton))
			{
				mouseDown = true;
				mouseButtonIcons.transform.GetChild(pointCount - 1).GetChild(randomMouseButton).gameObject.SetActive(false);
			}
			else if(Input.GetMouseButton(randomMouseButton) && mouseDown)
			{
				movePointer = true;
			}
			else if(Input.GetMouseButtonUp(randomMouseButton) && movePointer == true && mouseDown)
			{
				ResetToLastPoint();
			}
			
			if(mouseInRange == false && mouseDown)
			{
				ResetToLastPoint();
			}
		}
		
		if(movePointer)
		{
			Vector3 pathDirection = (path[pathCount].position - pointer.position).normalized * pointerSpeed * Time.deltaTime;
			pointer.position += pathDirection;
			
			if(Vector3.Distance(path[pathCount].position, pointer.position) < minNodeDistance && mouseDown)
			{
				pathCount++;
			}
			if(Vector3.Distance(qtePoints[pointCount].position, pointer.position) < minNodeDistance && mouseDown)
			{
				pointCount++;
				randomMouseButton = Random.Range(0, 2);
				mouseButtonIcons.transform.GetChild(pointCount - 1).GetChild(randomMouseButton).gameObject.SetActive(true);
				movePointer = false;
				mouseDown = false;
			}
		}
	}
	
	public void StartTask()
	{
		if(taskComplete == false && taskStarted == false)
        {
            //escMenu.gameObject.SetActive(false);
            escapeMessage.SetActive(true);
			taskIcon.SetActive(false);
			taskStarted = true;
			randomMouseButton = Random.Range(0, 2);
			mouseButtonIcons.transform.GetChild(pointCount - 1).GetChild(randomMouseButton).gameObject.SetActive(true);
		}
	}
	
	public void ResetToLastPoint()
	{
		movePointer = false;
		mouseDown = false;
		mouseButtonIcons.transform.GetChild(pointCount - 1).GetChild(randomMouseButton).gameObject.SetActive(false);
		for(int i = pathCount - 1; i < path.Count; i--)
		{
			if(path[i].gameObject.tag == "point")
			{
				pointer.position = path[i].position;
				pathCount = i + 1;

				randomMouseButton = Random.Range(0, 2);
				mouseButtonIcons.transform.GetChild(pointCount - 1).GetChild(randomMouseButton).gameObject.SetActive(true);
				break;
			}
		}
		print("reset");
	}
}
