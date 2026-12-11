using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class pointerPath : MonoBehaviour
{
	[Header("////DEV NOTES////\n1. Make sure the path starts with a QTE (Red Ball)\n2. Make sure there is an end joint")]
	public bool StartCleaning;
	public bool Clean;
	
	[SerializeField] taskManager sceneManager;
	[SerializeField] int taskNumber;
	[Space(5)]
	
	////Mouse Position
	[SerializeField] float timeBeforeReset;
	bool outOfRange;
	float resetTimer;
	//RaycastHit hitPoint;
	
	////Pathing
	GameObject cleaningPathGroup;
	[SerializeField] float pathSpeed;
	[SerializeField] float qteSpeed;
	[SerializeField] float qteDistance;
	[SerializeField] float pointerDistance;
	
	[Space(5)]
	
	[SerializeField] Transform dirtUI;
	
	[Space(5)]
	
	[SerializeField] GameObject mouseGUI;
	GameObject mouseQTE;
	
	List<Transform> pathPos = new List<Transform>();
	
	float pathPro;
	int targetCount;
	int clickIconCount;
	bool pointerMove;
	bool qteWindow;
	int randomQTE;
	Transform targetObj;
	Transform endPoint;
	bool QTE;
	bool firstPoint;
	bool lastQTE;
	GameObject Player;
	
	void Start()
	{
		transform.parent.GetChild(0).gameObject.SetActive(false);
		transform.parent.GetChild(1).gameObject.SetActive(false);
		dirtUI.GetChild(0).gameObject.SetActive(true);
		dirtUI.GetChild(1).gameObject.SetActive(false);
		
		////Scaling Variables
		pathSpeed = pathSpeed * transform.parent.localScale.x;
		qteSpeed = qteSpeed * transform.parent.localScale.x;
		qteDistance = qteDistance * transform.parent.localScale.x;
		pointerDistance = pointerDistance * transform.parent.localScale.x;
		
		////Mouse Position
		//camScript = Camera.main.gameObject.GetComponent<camInteraction>();
		GetComponent<SphereCollider>().radius = qteDistance * 5.2f;
		resetTimer = timeBeforeReset;
		
		////Pathing
		cleaningPathGroup = transform.parent.gameObject;
		Clean = false;
		firstPoint = true;
		targetCount = 0;
		clickIconCount = 0;
		pathPro = pathSpeed;
		pointerMove = false;
		qteWindow = false;
		lastQTE = false;
		
		////Cleaning
		Player = GameObject.FindWithTag("Player");
		
		foreach(Transform child in transform.parent)
		{
			if(child.gameObject.tag == "point" || child.gameObject.tag == "dot")
			{
				pathPos.Add(child);
			}
		}
		
		foreach(Transform point in pathPos)
		{
			if(point.gameObject.tag == "point")
			{
				endPoint = point;
			}
		}
		
		////DISABLING MINI GAME POINTS////
		foreach(Transform pointPos in pathPos)
		{
			pointPos.gameObject.SetActive(false);
			gameObject.GetComponent<MeshRenderer>().enabled = false;
		}
	}
	
	void Update()
	{
		if(StartCleaning)
		{
			////ENABLING MINI GAME POINTS////
			foreach(Transform pointPos in pathPos)
			{
				pointPos.gameObject.SetActive(true);
				gameObject.GetComponent<MeshRenderer>().enabled = true;
			}
			////Mouse Position
			Ray mousePos = Camera.main.ScreenPointToRay(Input.mousePosition);
			if(Physics.Raycast(mousePos.origin, mousePos.direction, out RaycastHit hit))
			{
				if(hit.collider.gameObject.tag == "pointer" && firstPoint == false)
				{
					outOfRange = false;
				}
				else if(firstPoint == false)
				{
					outOfRange = true;
				}
			}
			
			if(Vector3.Distance(transform.position, Input.mousePosition) > pointerDistance && firstPoint == false)
			{
				outOfRange = false;
			}
			else if(Vector3.Distance(transform.position, Input.mousePosition) < pointerDistance && firstPoint == false)
			{
				print(outOfRange);
				outOfRange = true;
			}
			
			if(outOfRange && firstPoint == false)
			{
				resetTimer -= 1 * Time.deltaTime;
				if(resetTimer <= 0)
				{
					//resetQTE();
					outOfRange = false;
				}
			}
			else if (outOfRange == false && pointerMove == false)
			{
				//resetTimer = timeBeforeReset;
			}
			
			////Pathing
			if(pointerMove)
			{
				Vector3 direction = pathPos[targetCount].position - transform.position;
				
				transform.position += new Vector3(direction.x, direction.y, direction.z).normalized * pathPro * Time.deltaTime;
			}
			
			if(Vector3.Distance(pathPos[targetCount].position, transform.position) < qteDistance && qteWindow == false && QTE)
			{
				targetObj = pathPos[targetCount];
				pathPro = qteSpeed;
				randomQTE = Random.Range(0, 2);
				print($"Press: {randomQTE}");
				mouseQTE = mouseGUI.transform.GetChild(clickIconCount).GetChild(randomQTE).gameObject;
				mouseQTE.SetActive(true);
				qteWindow = true;
			}
			
			else if(Vector3.Distance(pathPos[targetCount].position, transform.position) < (0.1f * transform.parent.localScale.x) && firstPoint == false)
			{
				targetCount++;
				targetObj = pathPos[targetCount - 1];
			}
			
			if(qteWindow)
			{
				if(Input.GetMouseButtonDown(randomQTE))
				{
					//firstPoint = false;
					pointerMove = true;
					pathPro = pathSpeed;
					targetCount++;
					clickIconCount++;
					mouseQTE.SetActive(false);
					if(lastQTE)
					{
						gameObject.GetComponent<MeshRenderer>().enabled = false;
						print("end");
						
						foreach(Transform pointPos in pathPos)
						{
							if(pointPos.tag == "point" || pointPos.tag == "dot")
							{
								pointPos.gameObject.SetActive(false);
							}
						}
						
						sceneManager.taskComplete(taskNumber - 1);

						Clean = true;
						StartCleaning = false;
						qteWindow = false;
					}
				}
				
				else if(Vector3.Distance(targetObj.position, transform.position) > qteDistance && QTE && firstPoint == false)
				{
					resetQTE();
					print("dis");
				}
			}
		}
	}
	
	public void resetQTE()
	{
		firstPoint = true;
		pointerMove = false;
		transform.position = pathPos[0].position;
		pathPro = pathSpeed;
		qteWindow = false;
		targetObj = null;
		targetCount = 0;
		clickIconCount = 0;
		//print("QTE Reset");
		StartCleaning = true;
	}
	
	
	void OnTriggerStay(Collider col)
	{
		if(col.gameObject.tag == "point")
		{
			QTE = true;
			if(col.transform == endPoint)
			{
				lastQTE = true;
			}
			else
			{
				lastQTE = false;
			}
		}
	}
	
	void OnTriggerExit(Collider other)
	{
		if(other.gameObject.tag == "point")
		{
			QTE = false;
			firstPoint = false;
		}
	}
	
	
	#if UNITY_EDITOR
	void OnDrawGizmos()
	{
		Gizmos.color = Color.green;
		foreach(Transform point in pathPos)
		{
			if(point.gameObject.tag == "point")
			{
				Gizmos.DrawWireSphere(point.position, qteDistance);
			}
		}
	}
	#endif
}
