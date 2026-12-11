using System;
using System.Collections;
using System.Collections.Generic;
//using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.ProBuilder.MeshOperations;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
	public enum SURFACETYPE {None, Ground, Wall};
	private SURFACETYPE SurfaceType = SURFACETYPE.None;
	
	//Player parameters
	public static Vector3 _playerDirection;
	public static Vector3 _strafeDirection;
	public static Vector3 _wallrunForce;
	public static float _playerAcceleration;
	public static float _playerCounterAcceleration;
	public static float _playerJumpForce;
	public static float _maxPlayerSpeed;
	
	//Physics
	public static Vector3 _velocityDirection;
	public static Vector3 _additionalForce;
	public static Rigidbody _playerRB;
	
	//Generic bool
	public static bool _canMove;
	public static bool _limitSpeed;
	public bool _hasRecentlyRespawned; //added by JS for respawn code

	
	//Wallrunning
	public static bool _canWallRun;
	
	[HideInInspector] public bool isGrounded;
	[HideInInspector] public bool isWallrunning;
	
	#region Inspector Variables
	public Transform _playerBody;
	[SerializeField] CapsuleCollider playerCapsule;
	[SerializeField] PhysicMaterial playerFriction;
	[SerializeField] PhysicMaterial playerSlippery;
	
	[Header("Movement Parameters")]
	public float maxWalkSpeed = 17f;
	public float maxSprintSpeed = 55f;
	[SerializeField] float accelerationForce = 20f;
	[SerializeField] float accelerationCounterForce = 10f;
	[SerializeField] float sprintMultiplier = 1.1f;
	[SerializeField] float strafeSpeed = 0.4f;
	[SerializeField] float inAirDownForce = 30f;
	[SerializeField] float maxSlopeAngle = 60;
	[SerializeField] float slideOffSurfaceForce = 3;
	[Header("Jump Parameters")]
	[SerializeField] float groundCheckDistance = 1.25f;
	[SerializeField] float jumpForce = 60;
	[SerializeField] float jumpCounterForce = 0.35f;
	[SerializeField] float maxJumpTime;
	[SerializeField] float slideJumpForce = 75f;
	[Header("Wallrunning")]
	[SerializeField] float minWallrunSpeed;
	[SerializeField] float wallSpeedMultiplier;
	[SerializeField] [Range(0, 1)] float wallSlowSpeed = 0.15f;
	[SerializeField] Vector2 wallJumpForce;
	[SerializeField] [Range(1, 10)] float minDistanceFromWall = 5;

	[Header("Object References")]
	public GameObject playerCamera;
	//public Animation jumpAnim;
	#endregion

	[HideInInspector] public SlidingDoneV2 slidingScript;

	Vector3 playerDirection;
	Vector3 jumpDirection;
	
	IEnumerator jumpRoutine;
	bool jumpActive;
	
	RaycastHit groundHit;
	RaycastHit wallHitRight;
	RaycastHit wallHitLeft;
	
	GameObject lastWall;
	
	bool isWallRight;
	bool isWallLeft;
	bool waitForGround;

	
	void OnEnable()
	{
		_canMove = true;
		_limitSpeed = true;
		jumpActive = false;
		_canWallRun = false;
		isWallrunning = false;
		_hasRecentlyRespawned = false;
		
		isWallLeft = false;
		isWallRight = false;
		waitForGround = false;

	}

	void Start()
	{
		_playerRB = GetComponent<Rigidbody>();
		slidingScript = GetComponent<SlidingDoneV2>();
		_playerRB.useGravity = true;
		playerCamera.SetActive(true);
		_canMove = true;
		_limitSpeed = true;
		_canWallRun = false;
		isWallrunning = false;
		
		isWallLeft = false;
		isWallRight = false;
		waitForGround = false;
		
		jumpRoutine = JumpTiming();
	}
	
	void Update()
	{
		GroundCheck();
		WallCheck();
		StartCoroutine(CheckIfRespawned());
		if(_canMove)
		{
			switch(SurfaceType)
			{
				case SURFACETYPE.None:
					AirMovement();
					break;
					
				case SURFACETYPE.Ground:
					BasicMovement();
					break;
					
				case SURFACETYPE.Wall:
					WallrunMovement();
					break;
					
				default:
					AirMovement();
					break;
			}
		}
	}
	
	void FixedUpdate()
	{
		_velocityDirection *= Time.deltaTime * 50;
		_velocityDirection += _playerRB.velocity;
		_playerRB.velocity = _velocityDirection;
		_velocityDirection = new Vector3(0, 0, 0);
		
		_additionalForce *= Time.deltaTime * 50;
		_playerRB.AddForce(_additionalForce);
		_additionalForce = new Vector3(0, 0, 0);
	}


	IEnumerator CheckIfRespawned() 
	{
		if (_hasRecentlyRespawned) 
		{
			_playerRB.velocity = Vector3.zero;
			_canMove = false;
			yield return new WaitForSeconds(0.1f);
			_hasRecentlyRespawned = false;
			_canMove = true;
		}
	}

	#region Movement Behaviour
	void BasicMovement()
	{
		playerCapsule.material = playerFriction;
		//_playerRB.useGravity = true;
		_playerRB.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;
		
		#region Sprinting
		if(Controls.IsSprinting)
		{
			_playerAcceleration = accelerationForce * sprintMultiplier;
			_maxPlayerSpeed = maxSprintSpeed;
			_playerCounterAcceleration = accelerationCounterForce * sprintMultiplier;
		}
		else
		{
			
			_playerAcceleration = accelerationForce;
			_maxPlayerSpeed = maxWalkSpeed;
			_playerCounterAcceleration = accelerationCounterForce;
		}
		#endregion
		
		SpeedCheck();
		
		#region Forward Movement
		if(isGrounded && SlopeCheck())
		{
			if(Input.GetKey(Controls.SpeedUp))
			{
				
				Vector3 surfaceForward = Vector3.ProjectOnPlane(_playerBody.forward, groundHit.normal) + _playerBody.up * Vector3.Dot(_playerBody.forward, -groundHit.normal);
				_playerDirection = surfaceForward * _playerAcceleration;
				
				StartCoroutine(PlaySFX(SoundEffect.Ev_Player_Step));
			}
			else if(Input.GetKey(Controls.SlowDown))
			{
				Vector3 surfaceForward = Vector3.ProjectOnPlane(_playerBody.forward, groundHit.normal) + _playerBody.up * Vector3.Dot(_playerBody.forward, -groundHit.normal);
				_playerDirection = -surfaceForward * _playerAcceleration;

				StartCoroutine(PlaySFX(SoundEffect.Ev_Player_Step));
			}
			else
			{
				_playerDirection = new Vector3(0, 0, 0);
			}
		}
		else
		{
			SurfaceType = SURFACETYPE.None;
			return;
		}
		
		_additionalForce += _playerDirection;
		//print("Acceleration: " + _additionalForce);
		#endregion
		
		#region Strafe Movement
		if(Input.GetKey(Controls.RightStrafe))
		{
			_velocityDirection += _playerBody.right * strafeSpeed;
		}
		else if(Input.GetKey(Controls.LeftStrafe))
		{
			_velocityDirection += -_playerBody.right * strafeSpeed;
		}
		#endregion
		
		#region Mid-Air Down Force
		if(Input.GetKey(slidingScript.slideKey) && !isGrounded && !slidingScript.Sliding && !Controls.IsJumping)
		{
			StopJump();
			_additionalForce -= new Vector3(0, inAirDownForce, 0);
		}
		#endregion
		
		#region Jump Movement
		if(Controls.IsJumping && !jumpActive && isGrounded)
		{
			_playerJumpForce = jumpForce;
			if(slidingScript.Sliding)
			{
				_playerJumpForce = slideJumpForce;
			}
			jumpActive = true;
			StartCoroutine(JumpTiming());
		}
		else if(!Controls.IsJumping && jumpActive)
		{
			StopJump();
		}
		
		if(jumpActive)
		{
			Jump();
		}
		#endregion
	}
	
	void AirMovement()
	{
		playerCapsule.material = playerFriction;
		//_playerRB.useGravity = true;
		_playerRB.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;
		
		#region Sprinting
		if(Controls.IsSprinting)
		{
			_playerAcceleration = accelerationForce * sprintMultiplier;
			_maxPlayerSpeed = maxSprintSpeed;
			_playerCounterAcceleration = accelerationCounterForce * sprintMultiplier;
		}
		else
		{
			_playerAcceleration = accelerationForce;
			_maxPlayerSpeed = maxWalkSpeed;
			_playerCounterAcceleration = accelerationCounterForce;
		}
		#endregion
		
		SpeedCheck();
		
		#region Forward Movement
		if(Input.GetKey(Controls.SpeedUp))
		{
			_playerDirection = _playerBody.forward * _playerAcceleration;
		}
		else if(Input.GetKey(Controls.SlowDown))
		{
			_playerDirection = -_playerBody.forward * _playerAcceleration;
		}
		else
		{
			_playerDirection = new Vector3(0, 0, 0);
		}
		
		_additionalForce += _playerDirection;
		//print("Acceleration: " + _additionalForce);
		#endregion
		
		#region Strafe Movement
		if(Input.GetKey(Controls.RightStrafe))
		{
			_velocityDirection += _playerBody.right * strafeSpeed;
		}
		else if(Input.GetKey(Controls.LeftStrafe))
		{
			_velocityDirection += -_playerBody.right * strafeSpeed;
		}
		#endregion
		
		#region Mid-Air Down Force
		if(Input.GetKey(slidingScript.slideKey) && !isGrounded && !slidingScript.Sliding && !Controls.IsJumping)
		{
			StartCoroutine(PlaySFX(SoundEffect.Ev_Landing_Riser));
			StopJump();
			_additionalForce -= new Vector3(0, inAirDownForce, 0);
		}
		#endregion
		
		#region Jump Movement
		if(!Controls.IsJumping && jumpActive)
		{
			StopJump();
		}
		
		if(jumpActive)
		{
			Jump();
		}
		#endregion
	}
	
	void WallrunMovement()
	{
		if(Input.GetKey(Controls.SlowDown) || _playerRB.velocity.magnitude < minWallrunSpeed)
		{
			StopWallrun();
			return;
		}

		StartCoroutine(PlaySFX(SoundEffect.Ev_Player_Wall_Step));

		playerCapsule.material = playerSlippery;
		_playerRB.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;
		
		print("Wallrunning");
		
		#region Wall Direction
		if(isWallRight)
		{
			lastWall = wallHitRight.collider.gameObject;
			_wallrunForce = Vector3.Cross(wallHitRight.normal, -_playerBody.up);
			//_wallrunForce *= _playerRB.velocity.magnitude;
		}
		else if(isWallLeft)
		{
			lastWall = wallHitLeft.collider.gameObject;
			_wallrunForce = Vector3.Cross(wallHitLeft.normal, _playerBody.up);
			//_wallrunForce *= _playerRB.velocity.magnitude;
		}
		else
		{
			StopWallrun();
			return;
		}
		#endregion
		
		#region Forward Movement
		if(Input.GetKey(Controls.SpeedUp))
		{
			_wallrunForce *= _playerRB.velocity.magnitude * wallSpeedMultiplier;
		}
		else _wallrunForce *= 1 - wallSlowSpeed;
		//print("Acceleration: " + _additionalForce);
		#endregion
		
		#region Wall Jump
		if(Input.GetKeyDown(Controls.Jump))
		{
			//if(isWallRight) StartCoroutine(wallHitRight.collider.gameObject.GetComponent<Wallrunnable>().JumpBuffer());
			//else if(isWallLeft) StartCoroutine(wallHitLeft.collider.gameObject.GetComponent<Wallrunnable>().JumpBuffer());
			WallJump();
			return;
		}
		#endregion
		
		//_wallrunForce *= _playerRB.velocity.magnitude;
		_additionalForce += _wallrunForce;
	}
	#endregion
	
	#region Basic Movement Functions
	void GroundCheck()
	{
		Vector3 lineDir = _playerBody.position;
		lineDir.y -= groundCheckDistance;
		if(Physics.Raycast(_playerBody.position, lineDir - _playerBody.position, out groundHit, groundCheckDistance, LayerMask.GetMask("Ground")))
		{
			SurfaceType = SURFACETYPE.Ground;
			isGrounded = true;
			waitForGround = false;
			//jumpAnim.Stop();
		}
		else isGrounded = false;
	}
	
	void SpeedCheck()
	{
		if(_playerRB.velocity.magnitude > _maxPlayerSpeed && _limitSpeed)
		{
			_playerAcceleration -= _playerCounterAcceleration;
		}
	}
	
	bool SlopeCheck()
	{
		if(Vector3.Angle(_playerBody.up, groundHit.normal) < maxSlopeAngle)
		{
			return true;
		}
		else return false;
	}
	
	void Jump()
	{
		StartCoroutine(PlaySFX(SoundEffect.Ev_Player_Jump));
		_additionalForce.y += _playerJumpForce;
		_playerJumpForce -= jumpCounterForce;
		if(_playerJumpForce <= 0) _playerJumpForce = 0;
	}
	
	void StopJump()
	{
		if(jumpActive)
		{
			StopCoroutine(jumpRoutine);
			jumpActive = false;
		}
		_playerJumpForce = 0;
	}
	
	IEnumerator JumpTiming()
	{
		yield return new WaitForSeconds(maxJumpTime);
		StopJump();
	}
	#endregion

	#region Wallrun Functions
	void StartWallrun()
	{
		isWallrunning = true;
		SurfaceType = SURFACETYPE.Wall;
		StartCoroutine(PlaySFX(SoundEffect.Ev_Wall_Grab));
		//_playerRB.velocity = new Vector3(_playerRB.velocity.x, 0, _playerRB.velocity.z);
	}
	
	void StopWallrun()
	{
		isWallrunning = false;
		_canWallRun = false;
		waitForGround = true;
		SurfaceType = SURFACETYPE.None;
	}
	
	bool WallCheck()
	{
		if(_canWallRun)
		{
			isWallRight = Physics.Raycast(_playerBody.position, _playerBody.right, out wallHitRight, minDistanceFromWall);
			isWallLeft = Physics.Raycast(_playerBody.position, -_playerBody.right, out wallHitLeft, minDistanceFromWall);
			
			if((isWallLeft && wallHitLeft.collider.gameObject != lastWall) || (isWallRight && wallHitRight.collider.gameObject != lastWall)) 
				waitForGround = false;
			if(!isWallrunning && (isWallLeft || isWallRight) && !isGrounded && _playerRB.velocity.magnitude > minWallrunSpeed && !waitForGround) 
				StartWallrun();
		}
		else if(!_canWallRun && isWallrunning) StopWallrun();
		
		if(isWallLeft || isWallRight) return true;
		else
		{
			if(isWallrunning) StopWallrun();
			return false;
		}
	}
	
	void WallJump()
	{
		Vector2 jumpForce = (Camera.main.transform.forward * wallJumpForce.x) + (_playerBody.up * wallJumpForce.y);
		_playerJumpForce = jumpForce.magnitude;
		jumpActive = true;
		StartCoroutine(JumpTiming());
		

		_additionalForce += (Vector3) jumpForce;
		StopWallrun();
		
	}
	#endregion
	
	void OnCollisionStay(Collision col)
	{
		if(!isGrounded && SurfaceType != SURFACETYPE.Wall)
		{
			_additionalForce.y -= slideOffSurfaceForce;
		}
	}
	
#if UNITY_EDITOR
	void OnDrawGizmos()
	{
		Vector3 lineDir = _playerBody.position;
		lineDir.y -= groundCheckDistance;
		Gizmos.color = Color.red;
		Gizmos.DrawLine(_playerBody.position, lineDir);
		
		Vector3 groundDirection = Vector3.Cross(groundHit.normal, transform.right);
		Gizmos.color = Color.green;
		Gizmos.DrawLine(groundHit.point, groundHit.point + _playerDirection);
		Gizmos.DrawWireSphere(groundHit.point + _playerDirection, 1);
	}
#endif

	//audio implenentation stuff

	enum SoundEffect{ Ev_Airborne_Wind, Ev_Landing, Ev_Landing_Riser, Ev_Player_Jump, Ev_Player_Step, Ev_Wall_Run, Ev_Player_Wall_Step, Ev_Wall_Grab };
	bool stepSFXPlaying = false;

	IEnumerator PlaySFX(SoundEffect soundEffectToPlay)
	{
		switch (soundEffectToPlay)
		{
			case SoundEffect.Ev_Player_Step:
				if (!stepSFXPlaying) 
				{
				stepSFXPlaying = true;
				float normalizedSpeed = _playerRB.velocity.magnitude / (maxSprintSpeed / 2);
				yield return new WaitForSeconds(Mathf.Lerp(0.6f, 0.2f, normalizedSpeed));
				AkSoundEngine.PostEvent(soundEffectToPlay.ToString(), GameObject.Find("Player"));
				stepSFXPlaying = false;
				}
				yield break;
			case SoundEffect.Ev_Player_Jump:
				AkSoundEngine.PostEvent(soundEffectToPlay.ToString(), GameObject.Find("Player"));
				yield break;
			case SoundEffect.Ev_Landing_Riser:
				AkSoundEngine.PostEvent(soundEffectToPlay.ToString(), GameObject.Find("Player"));
				yield break;
			case SoundEffect.Ev_Landing:
				AkSoundEngine.PostEvent(soundEffectToPlay.ToString(), GameObject.Find("Player"));
				yield break;
			case SoundEffect.Ev_Airborne_Wind:
				AkSoundEngine.PostEvent(soundEffectToPlay.ToString(), GameObject.Find("Player"));
				yield break;
			case SoundEffect.Ev_Wall_Grab:
				AkSoundEngine.PostEvent(soundEffectToPlay.ToString(), GameObject.Find("Player"));
				yield break;
			case SoundEffect.Ev_Player_Wall_Step:
				if (!stepSFXPlaying)
				{
					stepSFXPlaying = true;
					float normalizedSpeed = _playerRB.velocity.magnitude / (maxSprintSpeed / 2);
					yield return new WaitForSeconds(Mathf.Lerp(0.3f, 0.1f, normalizedSpeed));
					AkSoundEngine.PostEvent(soundEffectToPlay.ToString(), GameObject.Find("Player"));
					stepSFXPlaying = false;
				}
				yield break;

				
		}
		
	}
}