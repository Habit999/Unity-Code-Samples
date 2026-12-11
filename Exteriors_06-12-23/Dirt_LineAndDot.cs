using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dirt_LineAndDot : MonoBehaviour
{
	[SerializeField] bool startCleaning;
	[SerializeField] bool clean;
	[Space(5)]
	[SerializeField] Transform pointer;
	[SerializeField] float normalSpeed;
	[SerializeField] float qteSpeed;
	[SerializeField] float qteDistance;
	
	[SerializeField] float qteTime;
	
	List<Transform> path = new List<Transform>();
	IDictionary<int, Transform> points = new Dictionary<int, Transform>();
	
	int nextPathPoint;
	bool nextPathIsPoint;
	float pointerSpeed;
	bool QTE;
	int randomQTE;
	GameObject qteTarget;
	bool isFirstPoint;
	
	float qteTimer;
	
	void Start()
	{
		startCleaning = false;
		clean = false;
		nextPathPoint = 0;
		nextPathIsPoint = false;
		pointerSpeed = normalSpeed;
		QTE = false;
		isFirstPoint = true;
		
		
		
		for(int i = 0; i < transform.childCount - 1; i++)
		{
			if(transform.GetChild(i).gameObject.tag == "point")
			{
				path.Add(transform.GetChild(i));
				points.Add(i, transform.GetChild(i));
			}
			
			else if(transform.GetChild(i).gameObject.tag == "dot")
			{
				path.Add(transform.GetChild(i));
			}
		}
	}
	
	void Update()
	{
		foreach(Transform point in points.Values)
		{
			if(point == path[nextPathPoint])
			{
				nextPathIsPoint = true;
			}
		}
		
		////QTE////
		if(QTE)
		{
			qteTimer -= 1 * Time.deltaTime;
			if(qteTimer <= 0)
			{
				resetQTE();
			}
			
			Ray mousePos = Camera.main.ScreenPointToRay(Input.mousePosition);
			if(Physics.Raycast(mousePos.origin, mousePos.direction, out RaycastHit hit))
			{
				if(hit.collider.gameObject == qteTarget && Input.GetMouseButtonDown(randomQTE))
				{
					print("complete");
					completedQTE();
				}
			}
		}
		
		if(Vector3.Distance(pointer.position, path[nextPathPoint].position) < qteDistance && nextPathIsPoint && QTE == false && isFirstPoint == false)
		{
			startQTE();
			print("qte started");
		}
		else if(Vector3.Distance(pointer.position, path[nextPathPoint].position) > qteDistance && QTE == false)
		{
			isFirstPoint = false;
		}
		/*else if(Vector3.Distance(pointer.position, path[nextPathPoint].position) > qteDistance && QTE)
		{
			QTE = false;
			qteTimer = qteTime;
			resetQTE();
		}*/
		
		////NEXT PATH POSITION////
		/*if(Vector3.Distance(pointer.position, path[nextPathPoint].position) < .2f)
		{
			nextPathPoint++;
		}*/
		
		////MOVE POINTER////
		if(startCleaning)
		{
			pointer.position += (path[nextPathPoint + 1].position - pointer.position).normalized * pointerSpeed * Time.deltaTime;
		}
	}
	
	void startQTE()
	{
		qteTarget = path[nextPathPoint].gameObject;
		qteTimer = qteTime;
		QTE = true;
		pointerSpeed = qteSpeed;
		randomQTE = Random.Range(0, 2);
		print(randomQTE);
	}
	
	void completedQTE()
	{
		QTE = false;
		pointerSpeed = normalSpeed;
		nextPathPoint++;
	}
	
	void resetQTE()
	{
		startCleaning = false;
		clean = false;
		nextPathPoint = 0;
		nextPathIsPoint = false;
		pointerSpeed = normalSpeed;
		QTE = false;
		qteTimer = qteTime;
		isFirstPoint = true;
		pointer.position = path[0].position;
	}
	
	
	#if UNITY_EDITOR
	void OnDrawGizmos()
	{
		Gizmos.color = Color.green;
		foreach(Transform pathPoint in points.Values)
		{
			Gizmos.DrawWireSphere(pathPoint.position, qteDistance);
		}
	}
	#endif
}
