using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Task_paintFence : MonoBehaviour
{
	[SerializeField] Transform fenceGroup;
	[SerializeField] RectTransform taskGUI;
	[SerializeField] RectTransform missedMessage;
	[SerializeField] Material paintedMaterial;
	[Space(5)]
	[SerializeField][Range(0, 1)] float maxRotation;
	[SerializeField][Range(0, 1)] float areaToComplete;
	[SerializeField] float arcSpeed;
	[HideInInspector] public bool taskComplete;
	
	itemInteraction interactionScript;
	RectTransform pivotPoint;
	
	float rotateDirection;
	bool startTask;
	
	void Start()
	{
		taskComplete = false;
		rotateDirection = 1;
		startTask = false;
		
		interactionScript = GameObject.FindWithTag("Player").GetComponent<itemInteraction>();
		pivotPoint = taskGUI.GetChild(1).gameObject.GetComponent<RectTransform>();
		
		missedMessage.gameObject.SetActive(false);
		foreach(RectTransform taskUI in taskGUI)
		{
			taskUI.gameObject.SetActive(false);
		}
		pivotPoint.gameObject.SetActive(false);
		taskGUI.gameObject.SetActive(false);
	}
	
	void Update()
	{
		if(startTask)
		{
			if(pivotPoint.rotation.z > maxRotation || pivotPoint.rotation.z < -maxRotation)
			{
				rotateDirection *= -1f;
			}
			pivotPoint.eulerAngles += new Vector3(0, 0, rotateDirection * arcSpeed * Time.deltaTime);
			print(2);
			
			if(Input.GetMouseButtonDown(0))
			{
				print(3);
				Click();
			}
		}
		
		///Exit Task
		if(Input.GetKeyDown(KeyCode.Escape) && startTask)
		{
			startTask = false;
			foreach(RectTransform taskUI in taskGUI)
			{
				taskUI.gameObject.SetActive(false);
			}
			pivotPoint.gameObject.SetActive(false);
			taskGUI.gameObject.SetActive(false);
			GameObject.FindWithTag("Player").GetComponent<movement>().canMove = true;
			GameObject.FindWithTag("Player").transform.GetChild(0).GetChild(0).gameObject.GetComponent<povCam>().canLook = true;
			print("exit");
		}
	}
	
	void Click()
	{
		///Complete
		if(pivotPoint.rotation.z < areaToComplete && pivotPoint.rotation.z > -areaToComplete)
		{
			startTask = false;
			taskComplete = true;
			interactionScript.fenceTaskCount++;
			foreach(RectTransform taskUI in taskGUI)
			{
				taskUI.gameObject.SetActive(false);
			}
			pivotPoint.gameObject.SetActive(false);
			taskGUI.gameObject.SetActive(false);
			
			foreach(Transform fence in fenceGroup)
			{
				if(fence.GetComponent<Renderer>() != null)
				{
					fence.GetComponent<Renderer>().material = paintedMaterial;
				}
				
				if(fence.childCount > 0)
				{
					foreach(Transform fenceChild1 in fence)
					{
						if(fenceChild1.GetComponent<Renderer>() != null)
						{
							fenceChild1.GetComponent<Renderer>().material = paintedMaterial;
						}
						
						if(fence.childCount > 0)
						{
							foreach(Transform fenceChild2 in fenceChild1)
							{
								if(fenceChild2.GetComponent<Renderer>() != null)
								{
									fenceChild2.GetComponent<Renderer>().material = paintedMaterial;
								}
							}
						}
					}
				}
			}
			
			GameObject.FindWithTag("Player").GetComponent<movement>().canMove = true;
			GameObject.FindWithTag("Player").transform.GetChild(0).GetChild(0).gameObject.GetComponent<povCam>().canLook = true;
		}
		///Missed
		else
		{
			StartCoroutine(QueueWrongPoint());
		}
	}
	
	public void startFenceTask()
	{
		taskGUI.gameObject.SetActive(true);
		foreach(RectTransform taskUI in taskGUI)
		{
			taskUI.gameObject.SetActive(true);
		}
		pivotPoint.gameObject.SetActive(true);
		startTask = true;
		print(1);
	}
	
	IEnumerator QueueWrongPoint()
	{
		startTask = false;
		missedMessage.gameObject.SetActive(true);
		yield return new WaitForSeconds(0.5f);
		missedMessage.gameObject.SetActive(false);
		startTask = true;
	}
}
