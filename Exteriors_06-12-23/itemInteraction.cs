using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class itemInteraction : MonoBehaviour
{
	[SerializeField] GameObject UIGameObject;
	[SerializeField] Transform Inventory;
	[SerializeField] GameObject throwBar;
	[SerializeField] Transform playerBody;
	[SerializeField] GameObject playerCam;
	[SerializeField] bool firstDay;
	[Space(5)]
	[SerializeField] GameObject binBagPrefab;
	[SerializeField] GameObject recycleBinBagPrefab;
	[Space(5)]
	[SerializeField] float interactionDistance;
	[SerializeField] float throwForce;
	[SerializeField] float throwTime;
	[Space(5)]
	[SerializeField] int wateringTaskNumber;
	[SerializeField] int plantsWateredToComplete;
	[HideInInspector] public int plantsWateredCount;
	[Space(5)]
	[SerializeField] int fencePaintingTaskNumber;
	[SerializeField] int fencesPaintedToComplete;
	[HideInInspector] public int fenceTaskCount;
	[Space(10)]
	[Header("<size=10>//This is a percentage of your throw time//</size>")]
	[SerializeField] [Range(1, 100)] float minForceToThrow;
	[Space(5)]
	[HideInInspector] public bool canOpenMenu;
	public bool doorMatTaskReady;
	
	List<GameObject> itemInv = new List<GameObject>();
	IDictionary<int, bool> invSlotFree = new Dictionary<int, bool>();
	IDictionary<int, GameObject> itemInSlot = new Dictionary<int, GameObject>();
	
	Task_plantWatering bushTaskScript;
	
	int invPos;
	Transform invSlotSelected;
	RaycastHit hit;
	
	float throwTimer;
	bool startThrow;
	
	bool actionInProgress;
	bool wateringTaskComplete;
	bool fenceTaskComplete;
	
	int trashPickupCount;
	
	void Start()
	{
		invSlotSelected = Inventory.GetChild(0);
		invPos = 0;
		throwTimer = 0;
		trashPickupCount = 0;
		plantsWateredCount = 0;
		throwBar.SetActive(false);
		startThrow = false;
		actionInProgress = false;
		wateringTaskComplete = false;
		fenceTaskComplete = false;
		canOpenMenu = true;
		
		invSlotFree.Add(0, false);
		invSlotFree.Add(1, false);
		itemInSlot.Add(0, null);
		itemInSlot.Add(1, null);
		
	}
	void Update()
	{
		if(firstDay == false)
		{
			GameObject.Find("SceneManager").GetComponent<taskManager>().startTaskManager = true;
		}
		
		Ray mouseCentre = Camera.main.ScreenPointToRay(new Vector2(Screen.width / 2, Screen.height / 2));
		
		foreach(Transform item in Inventory)
		{
			if(item.gameObject.tag == "ItemSlot")
			{
				itemInv.Add(item.gameObject);
			}
		}
		
		////PLAYER INTERACTIONS////
		if(Physics.Raycast(mouseCentre.origin, mouseCentre.direction, out hit, interactionDistance, LayerMask.GetMask("ItemLayer")))
		{
			////DAY TRANSITIONS////
			if(hit.collider.gameObject.tag == "Bed" && Input.GetKeyDown(KeyCode.E))
			{
				if(GameObject.Find("SceneManager").GetComponent<taskManager>().dayTasksComplete == true)
				{
					hit.collider.gameObject.GetComponent<dayProgression>().nextDay();
				}
			}
			
			if(hit.collider.gameObject.tag == "NoteBook" && Input.GetKeyDown(KeyCode.E) && firstDay)
			{
				GameObject.Find("SceneManager").GetComponent<taskManager>().startTaskManager = true;
				Destroy(hit.collider.gameObject);
			}
			
			////DOOR INTERACTION////
			if(hit.collider.gameObject.tag == "Door" && Input.GetKeyDown(KeyCode.E))
			{
				hit.collider.gameObject.GetComponent<doorCTRL>().Open = !hit.collider.gameObject.GetComponent<doorCTRL>().Open;
			}
			
			////INTERACTION WITH HOLDABLE OBJECTS////
			
			//DOOR MAT TASK INTERACTION
			if(hit.collider.gameObject.tag == "DoorMat" && Input.GetKeyDown(KeyCode.E) && itemInSlot[invPos].name == "Brush" && doorMatTaskReady)
			{
				if(hit.collider.gameObject.GetComponent<Task_DotClick>().taskComplete == false)
				{
					canOpenMenu = false;
					GetComponent<movement>().canMove = false;
					playerCam.GetComponent<povCam>().canLook = false;
					
					playerCam.transform.position = hit.collider.transform.GetChild(0).position;
					playerCam.transform.rotation = hit.collider.transform.GetChild(0).rotation;
					
					Cursor.lockState = CursorLockMode.None;
					Cursor.visible = true;
					
					hit.collider.gameObject.GetComponent<Task_DotClick>().startTask = true;
				}
			}
			
			if(hit.collider.gameObject.tag == "DoorMat" && Input.GetKeyDown(KeyCode.Escape))
			{
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
				
				hit.collider.gameObject.GetComponent<Task_DotClick>().ResetTask();
				GetComponent<movement>().canMove = true;
				playerCam.GetComponent<povCam>().canLook = true;
				
				canOpenMenu = true;
			}
			
			////CLEANING TASK INTERACTION////
			if(hit.collider.gameObject.tag == "Dirt" && Input.GetKeyDown(KeyCode.E) && itemInSlot[invPos].name == "Squeegee")
			{
				if(hit.collider.gameObject.GetComponent<Task_LineAndDot>().taskComplete == false)
				{
					canOpenMenu = false;
					playerBody.parent.gameObject.GetComponent<movement>().canMove = false;
					playerCam.GetComponent<povCam>().canLook = false;
					
					Inventory.gameObject.SetActive(false);
					
					Cursor.lockState = CursorLockMode.None;
					Cursor.visible = true;
					
					playerCam.transform.position = hit.collider.transform.GetChild(0).position;
					playerCam.transform.rotation = hit.collider.transform.GetChild(0).rotation;
					
					foreach(Transform taskPoint in hit.collider.transform)
					{
						taskPoint.gameObject.SetActive(true);
					}
					
					hit.collider.gameObject.GetComponent<Task_LineAndDot>().taskIcon.SetActive(false);
					hit.collider.gameObject.GetComponent<Task_LineAndDot>().StartTask();
				}
			}
		
			if(hit.collider.gameObject.tag == "Dirt" && Input.GetKeyDown(KeyCode.Escape))
			{
				Inventory.gameObject.SetActive(true);
				
				hit.collider.gameObject.GetComponent<Task_LineAndDot>().ResetToLastPoint();
				if(hit.collider.gameObject.GetComponent<Task_LineAndDot>().taskComplete == false)
				{
					hit.collider.gameObject.GetComponent<Task_LineAndDot>().taskIcon.SetActive(true);
				}
				
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
				
				foreach(Transform taskPoint in hit.collider.transform)
				{
					if(taskPoint.gameObject.name != "TaskIcon")
					{
						taskPoint.gameObject.SetActive(false);
					}
				}
				
				hit.collider.gameObject.GetComponent<Task_LineAndDot>().escapeMessage.SetActive(false);
				playerBody.parent.gameObject.GetComponent<movement>().canMove = true;
				playerCam.GetComponent<povCam>().canLook = true;
				
				canOpenMenu = true;
			}
			
			
			////PICK UP ITEM////
			if(hit.collider.gameObject.tag == "Item" && Input.GetKeyDown(KeyCode.E) && invSlotFree[invPos] == false)
			{
				throwTimer = 0;
				hit.collider.gameObject.GetComponent<item>().toggleCollidersOff();
				
				Rigidbody hitRB = hit.collider.gameObject.GetComponent<Rigidbody>();
				hitRB.useGravity = false;
				hitRB.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePosition;
				
				itemInSlot[invPos] = hit.collider.gameObject;
				
				hit.collider.transform.position = playerBody.GetChild(invPos).position;
				hit.collider.transform.parent = playerBody.GetChild(invPos);
				hit.collider.transform.rotation = Quaternion.LookRotation(playerBody.GetChild(invPos).transform.forward);
				
				RawImage itemIcon = itemInv[invPos].transform.GetChild(0).GetChild(0).GetComponent<RawImage>();
				itemIcon.texture = hit.transform.gameObject.GetComponent<item>().inventoryImage;
				Color tempColor = itemIcon.color;
				tempColor.a = 1;
				itemIcon.color = tempColor;
				
				invSlotFree[invPos] = true;
			}
			
			////PICKING UP TRASH////
			if(hit.collider.gameObject.tag == "Trash" && Input.GetKeyDown(KeyCode.E))
			{
				if(trashPickupCount + 1 >= 5)
				{
					int currentInvPos = 0;
					foreach(bool slotFree in invSlotFree.Values)
					{
						if(slotFree == false)
						{
							trashPickupCount = 0;
							
							GameObject binBag = Instantiate(binBagPrefab, playerBody.GetChild(invPos).position, binBagPrefab.transform.rotation);
							
							Rigidbody binBagRB = binBag.GetComponent<Rigidbody>();
							binBagRB.useGravity = false;
							binBagRB.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePosition;
							binBag.transform.parent = playerBody.GetChild(invPos);
							binBag.transform.position = playerBody.transform.GetChild(currentInvPos).position;
							binBag.transform.rotation = playerBody.transform.GetChild(currentInvPos).rotation;
							itemInSlot[currentInvPos] = binBag;
							RawImage itemIcon = itemInv[currentInvPos].transform.GetChild(0).GetChild(0).GetComponent<RawImage>();
							itemIcon.texture = binBag.transform.gameObject.GetComponent<item>().inventoryImage;
							Color tempColor = itemIcon.color;
							tempColor.a = 1;
							itemIcon.color = tempColor;
							invSlotFree[currentInvPos] = true;
							Destroy(hit.collider.gameObject);
							binBag.GetComponent<item>().toggleCollidersOff();

							break;
						}
						
						currentInvPos++;
					}
				}
				
				else
				{
					Destroy(hit.collider.gameObject);
					trashPickupCount++;
				}
			}
			
			if(hit.collider.gameObject.tag == "Bin" && Input.GetKeyDown(KeyCode.E))
			{
				if(itemInSlot[invPos] == binBagPrefab || itemInSlot[invPos].gameObject.name == "TrashBag(Clone)" || itemInSlot[invPos].gameObject.name == "TrashBag" || itemInSlot[invPos].gameObject.name == "TrashBag (1)")
				{
					if(hit.collider.gameObject.GetComponent<binTaskController>().startBinTask)
					{
						removeItemFromHand();
						hit.collider.gameObject.GetComponent<binTaskController>().trashCount++;
					}
				}
				else if(itemInSlot[invPos] == recycleBinBagPrefab || itemInSlot[invPos].gameObject.name == "RecycleTrashBag(Clone)" || itemInSlot[invPos].gameObject.name == "RecycleTrashBag")
				{
					if(hit.collider.gameObject.GetComponent<binTaskController>().startRecycleTask)
					{
						removeItemFromHand();
						hit.collider.gameObject.GetComponent<binTaskController>().recycleBags++;
					}
				}
			}
			
			////WATERING PLANTS TASK////
			if(itemInSlot[invPos] != null)
			{
				if(hit.collider.gameObject.tag == "Plant" && Input.GetMouseButton(0) && itemInSlot[invPos].name == "WateringCan")
				{
					actionInProgress = true;
					playerBody.GetChild(invPos).gameObject.GetComponent<Animator>().SetBool("Watering", true);
					bushTaskScript = hit.collider.gameObject.GetComponent<Task_plantWatering>();
					bushTaskScript.startWatering = true;
				}
				else
				{
					if(bushTaskScript != null)
					{
						bushTaskScript.startWatering = false;
						playerBody.GetChild(invPos).gameObject.GetComponent<Animator>().SetBool("Watering", false);
						actionInProgress = false;
					}
				}
				
				if(plantsWateredCount >= plantsWateredToComplete && wateringTaskComplete == false)
				{
					GameObject.Find("SceneManager").GetComponent<taskManager>().taskComplete(wateringTaskNumber - 1);
					wateringTaskComplete = true;
				}
			}
			
			////BIRD HOUSE TASK////
			if(hit.collider.gameObject.tag == "BirdHouse" && Input.GetKeyDown(KeyCode.E))
			{
				if(itemInSlot[invPos] == GameObject.Find("BirdFood"))
				{
					removeItemFromHand();
					
					hit.collider.gameObject.GetComponent<Task_birdFeeder>().triggerTaskComplete();
				}
			}
			
			////OUTDOOR LIGHT BULB TASK////
			if(hit.collider.gameObject.tag == "OutdoorLight" && Input.GetKeyDown(KeyCode.E))
			{
				if(itemInSlot[invPos] == GameObject.Find("LightBulb"))
				{
					removeItemFromHand();
					
					hit.collider.gameObject.GetComponent<Animator>().SetTrigger("fixBulb");
				}
			}
			
			////LEAF PILE CLEANUP TASK////
			if(hit.collider.gameObject.tag == "LeafPile" && Input.GetKeyDown(KeyCode.E))
			{
				int currentInvPos = 0;
				foreach(bool slotFree in invSlotFree.Values)
				{
					if(slotFree == false)
					{
						Destroy(hit.collider.gameObject);
						
						GameObject recycleBinBag = Instantiate(recycleBinBagPrefab, playerBody.GetChild(invPos).position, recycleBinBagPrefab.transform.rotation);
						recycleBinBag.transform.parent = playerBody.GetChild(invPos);
						recycleBinBag.transform.position = playerBody.transform.GetChild(currentInvPos).position;
						recycleBinBag.transform.rotation = playerBody.transform.GetChild(currentInvPos).rotation;
						
						Rigidbody recycleBinBagRB = recycleBinBag.GetComponent<Rigidbody>();
						recycleBinBagRB.useGravity = false;
						recycleBinBagRB.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePosition;
						
						itemInSlot[currentInvPos] = recycleBinBag;
						
						RawImage itemIcon = itemInv[currentInvPos].transform.GetChild(0).GetChild(0).GetComponent<RawImage>();
						itemIcon.texture = recycleBinBag.transform.gameObject.GetComponent<item>().inventoryImage;
						Color tempColor = itemIcon.color;
						tempColor.a = 1;
						itemIcon.color = tempColor;
						
						invSlotFree[currentInvPos] = true;
						
						recycleBinBag.gameObject.GetComponent<item>().toggleCollidersOff();
						break;
					}
					
					currentInvPos++;
				}
			}
			
			////BONUS LETTER////
			if(hit.collider.gameObject.tag == "BonusLetter" && Input.GetKeyDown(KeyCode.E))
			{
				playerCam.GetComponent<povCam>().canLook = !playerCam.GetComponent<povCam>().canLook;
				GetComponent<movement>().canMove = !GetComponent<movement>().canMove;
				hit.collider.gameObject.GetComponent<BonusLetter>().opened = !hit.collider.gameObject.GetComponent<BonusLetter>().opened;
			}
			
			////FENCE TASK////
			if(hit.collider.gameObject.tag == "Fence" && Input.GetKeyDown(KeyCode.E) && hit.collider.gameObject.GetComponent<Task_paintFence>().taskComplete == false && itemInSlot[invPos] == GameObject.Find("PaintBrush"))
			{
				gameObject.GetComponent<movement>().canMove = false;
				playerCam.GetComponent<povCam>().canLook = false;
				hit.collider.gameObject.GetComponent<Task_paintFence>().startFenceTask();
			}
			if(fenceTaskCount >= fencesPaintedToComplete && fenceTaskComplete == false)
			{
				GameObject.Find("SceneManager").GetComponent<taskManager>().taskComplete(fencePaintingTaskNumber - 1);
				fenceTaskComplete = true;
			}
		
		}
		for(int i = 0; i < itemInSlot.Count; i++)
		{
			if(itemInSlot[i] != null)
			{
				itemInSlot[i].transform.position = playerBody.GetChild(i).position;
				itemInSlot[i].transform.rotation = playerBody.GetChild(i).rotation;
			}
		}
		////DROP ITEM
		/*if(Input.GetKeyDown(KeyCode.G) && invSlotFree[invPos] == true)
		{
			itemIcon = itemInv[invPos].transform.GetChild(0).GetChild(0).GetComponent<RawImage>();
			Color tempColor = itemIcon.color;
			tempColor.a = 0;
			itemIcon.color = tempColor;
			
			itemInSlot[invPos].GetComponent<item>().colliderToggle = true;
			Rigidbody itemRB = itemInSlot[invPos].GetComponent<Rigidbody>();
			itemRB.useGravity = true;
			itemRB.constraints = RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezeRotationX;
			
			itemInSlot[invPos].transform.parent = null;
			itemInSlot[invPos].transform.position = Camera.main.transform.position + Camera.main.transform.forward * 2;
			itemInSlot[invPos] = null;
			invSlotFree[invPos] = false;
		}*/
		
		
		//Mouse Position Indicator
		
		if(actionInProgress == false)
		{
			if(Input.mouseScrollDelta.y > 0)
			{
				invPos += 1;
				if(invPos > 1)
				{
					invPos = 0;
				}
			}
			else if(Input.mouseScrollDelta.y < 0)
			{
				invPos -= 1;
				if(invPos < 0)
				{
					invPos = 1;
				}
			}
		}
		

		invSlotSelected.position = itemInv[invPos].transform.position;
		
		////CHARGED THROW////
		if(Input.GetKeyDown(KeyCode.Q) && startThrow == false && invSlotFree[invPos] == true)
		{
			throwTimer = 0;
			startThrow = true;
			throwBar.SetActive(true);
		}
		//Min force reached
		else if(Input.GetKeyUp(KeyCode.Q) && throwTimer > (throwTime * (minForceToThrow / 100)))
		{
			applyThrowForce();
		}
		//Min force not reached
		else if(Input.GetKeyUp(KeyCode.Q) && throwTimer < (throwTime * (minForceToThrow / 100)))
		{
			startThrow = false;
			throwBar.SetActive(false);
		}
		
		if(startThrow)
		{
			throwTimer += 1 * Time.deltaTime;
			throwBar.GetComponent<Slider>().value = throwTimer / throwTime;
			if(throwTimer >= throwTime)
			{
				applyThrowForce();
			}
		}
		
		
	}
	
	void removeItemFromHand()
	{
		RawImage itemIcon = itemInv[invPos].transform.GetChild(0).GetChild(0).GetComponent<RawImage>();
		Color tempColor = itemIcon.color;
		tempColor.a = 0;
		itemIcon.color = tempColor;
		
		GameObject tempObj = itemInSlot[invPos];
		itemInSlot[invPos] = null;
		invSlotFree[invPos] = false;
		Destroy(tempObj);
	}
	
	void applyThrowForce()
	{
		throwBar.SetActive(false);
		startThrow = false;
		RawImage itemIcon = itemInv[invPos].transform.GetChild(0).GetChild(0).GetComponent<RawImage>();
		Color tempColor = itemIcon.color;
		tempColor.a = 0;
		itemIcon.color = tempColor;
		
		itemInSlot[invPos].GetComponent<item>().toggleCollidersOn();
		Rigidbody itemRB = itemInSlot[invPos].GetComponent<Rigidbody>();
		itemRB.useGravity = true;
		itemRB.constraints = RigidbodyConstraints.None;
		
		itemInSlot[invPos].transform.parent = null;
		itemInSlot[invPos].transform.position = Camera.main.transform.position + Camera.main.transform.forward * 0.5f;
		itemInSlot[invPos].GetComponent<Rigidbody>().AddForce(Camera.main.transform.position + Camera.main.transform.forward * (throwForce * ((throwTimer / throwTime) * 100)));
		
		itemInSlot[invPos] = null;
		invSlotFree[invPos] = false;
		throwTimer = 0;
	}
}
