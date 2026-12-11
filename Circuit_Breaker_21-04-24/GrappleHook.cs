using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrappleHook : MonoBehaviour
{
	[HideInInspector] public static bool _isGrappling;
	
	[SerializeField] GameObject grappleLine;
	[Header("Mechanic Parameters")]
	[SerializeField] float grappleDistance;
	[SerializeField] Vector3 grappleOffset = new Vector3(0, 0.8f, 0);
	[Header("Grapple Spring Joint Parameters")]
	[SerializeField] float damper = 0.5f;
	[SerializeField] float maxDistance = 0f;
	[SerializeField] float minDistance = 0f;
	[SerializeField] float spring = 10f;
	[SerializeField] float tolerance = 0.025f;
	
	RaycastHit grappleHit;
	
	Vector3 grappleTarget;
	
	SpringJoint grappleSpring;

	void OnEnable()
	{
		_isGrappling = false;
		
		grappleLine.SetActive(false);
	}
	
	void Update()
	{
		if(_isGrappling) DrawGrappleLine();
		
		if(Input.GetMouseButtonDown(Controls.mouseSecondary))
		{
			AkSoundEngine.PostEvent("Ev_Grapple_Deploy", GameObject.Find("Player"));
			_isGrappling = !_isGrappling;
			
			if(_isGrappling)
			{
				Ray crosshairDirection = Camera.main.ScreenPointToRay(new Vector2(Screen.width / 2, Screen.height / 2));
				if(Physics.Raycast(crosshairDirection.origin, crosshairDirection.direction, out grappleHit, grappleDistance, LayerMask.GetMask("GrapplePoint")))
				{
					DrawGrappleLine();
					
					if(grappleHit.collider.gameObject.layer == LayerMask.NameToLayer("GrapplePoint"))
					{
						AkSoundEngine.PostEvent("Ev_Grapple_Hit", GameObject.Find("Player"));
						grappleLine.SetActive(true);
						
						#region Custom Spring Joint
						grappleSpring = gameObject.AddComponent<SpringJoint>();
						grappleSpring.autoConfigureConnectedAnchor = false;
						grappleSpring.connectedBody = grappleHit.collider.gameObject.GetComponent<Rigidbody>();
						grappleSpring.damper = Vector3.Distance(transform.position, grappleHit.point) * damper;
						grappleSpring.maxDistance = maxDistance;
						grappleSpring.minDistance = minDistance;
						grappleSpring.spring = spring;
						grappleSpring.tolerance = tolerance;
						AkSoundEngine.PostEvent("Ev_Grapple_Reel_In", GameObject.Find("Player"));
						#endregion
						//Insert Audio for grapple deploy
					}
				}
				else
				{
					grappleLine.SetActive(false);
					_isGrappling = false;

					AkSoundEngine.PostEvent("Ev_Grapple_Stop", GameObject.Find("Player"));
				}
			}
			else
			{
				grappleLine.SetActive(false);
				if(grappleSpring != null) Destroy(grappleSpring);
				_isGrappling = false;
				AkSoundEngine.PostEvent("Ev_Grapple_Stop", GameObject.Find("Player"));
				AkSoundEngine.PostEvent("Ev_Player_Jump", GameObject.Find("Player"));
			}
		}
	}
	
	void DrawGrappleLine()
	{
		LineRenderer line = grappleLine.GetComponent<LineRenderer>();
		
		grappleTarget = grappleHit.point;
		line.SetPosition(0, transform.position + grappleOffset);
		line.SetPosition(1, grappleTarget);
	}
}
