using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class taskManager : MonoBehaviour
{
	[Header("Task Parameters")]
	[SerializeField] int maxTasksThisDay;
	[Space(1)]
	[SerializeField] RectTransform taskListGUI;
	[SerializeField] RectTransform taskListPopUp;
	[SerializeField] List<string> taskScript = new List<string>();
	/*[HideInInspector]*/ public bool startTaskManager;
	[Space(5)]
	[Header("Audio")]
	[SerializeField] AudioSource playerAudioSource;
	[SerializeField] AudioClip taskCompleteSound;
	[SerializeField] AudioClip dayCompleteSound;
	[SerializeField] AudioClip noteBookSound;
	
	IDictionary<string, bool> completedTasks = new Dictionary<string, bool>();
	List<RectTransform> taskPosition = new List<RectTransform>();
	List<Animator> guiTaskAnimator = new List<Animator>();
	
	[HideInInspector] public int completedTaskCount;
	bool updateTasks;
	bool toggleTaskMenu;
	[HideInInspector] public bool dayTasksComplete;
	
	[SerializeField] binTaskController binTaskScript;
	[SerializeField] string binTask;
	[SerializeField] string recycleTask;
	
	[SerializeField] playerMessage vaseMessage;
	
	bool waitingOnMessage;
	
	void Start()
	{
		startTaskManager = false;
		toggleTaskMenu = false;
		updateTasks = true;
		dayTasksComplete = false;
		waitingOnMessage = false;
		completedTaskCount = 0;
		
		//Disabling GUI Task List
		foreach(RectTransform taskPos in taskListPopUp.GetChild(1))
		{
			taskPos.gameObject.SetActive(false);
		}
		//Disabling Popup Task List
		foreach(RectTransform tickBox in taskListPopUp.GetChild(2))
		{
			tickBox.GetChild(0).GetChild(0).gameObject.SetActive(false);
			tickBox.gameObject.SetActive(false);
		}
		//Assigning Based On Task List
		for(int i = 0; i < taskScript.Count; i++)
		{
			completedTasks.Add(taskScript[i], false);
			taskListPopUp.GetChild(1).GetChild(i).gameObject.GetComponent<TextMeshProUGUI>().SetText($"Task {i + 1}: {taskScript[i]}");
			taskListPopUp.GetChild(1).GetChild(i).gameObject.SetActive(true);
			taskListPopUp.GetChild(2).GetChild(i).gameObject.SetActive(true);
		}
		//Assigning GUI Elements
		foreach(RectTransform pos in taskListGUI)
		{
			taskPosition.Add(pos);
			guiTaskAnimator.Add(pos.gameObject.GetComponent<Animator>());
			pos.gameObject.SetActive(false);
		}
	}
	
	void Update()
	{
		for(int i = 0; i < taskScript.Count; i++)
		{
			if(taskScript[i] == "Throw away trash")
			{
				binTaskScript.startBinTask = true;
			}
			if(taskScript[i] == "Clean the drain")
			{
				binTaskScript.startRecycleTask = true;
			}
			if(taskScript[i] == "Clean the door mat")
			{
				GameObject.FindWithTag("Player").GetComponent<itemInteraction>().doorMatTaskReady = true;
			}
		}
		
		if(startTaskManager)
		{
			////TAB TASK LIST////
			if(Input.GetKeyDown(KeyCode.Tab))
			{
				toggleTaskMenu = !toggleTaskMenu;
				playerAudioSource.clip = noteBookSound;
				playerAudioSource.Play();
				
				if(toggleTaskMenu)
				{
					taskListPopUp.gameObject.SetActive(true);
				}
				else
				{
					taskListPopUp.gameObject.SetActive(false);
				}
			}
			
			////GUI TASK LIST////
			if(updateTasks)
			{
				int index = 0;
				foreach(string scriptPos in completedTasks.Keys)
				{
					if(index >= 3)
					{
						break;
					}
					
					if(completedTasks[scriptPos] == false)
					{
						taskListGUI.GetChild(index).gameObject.SetActive(true);
						taskListGUI.GetChild(index).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().SetText(scriptPos);
						index++;
					}
					
					else if(completedTasks[scriptPos])
					{
						taskListGUI.GetChild(index).gameObject.SetActive(false);
					}
				}
			}
			
			/*foreach(RectTransform taskPos in taskPosition)
			{	
				if(completedTasks[taskPos.GetChild(0).gameObject.GetComponent<TMP_InputField>().text])
				{
					taskPos.gameObject.SetActive(false);
				}
			}*/
		}
		
		if(completedTaskCount >= maxTasksThisDay && dayTasksComplete == false)
		{
			dayComplete();
		}
		
		if(dayTasksComplete)
		{
			if(waitingOnMessage == false && GetComponent<playerMessage>().newMessage())
			{
				waitingOnMessage = true;
			}
			
			vaseMessage.isTrigger = true;
		}
	}

	/*void checkTasks()
	{
		completedTasks = new Dictionary<string, bool>();
		
		for(int i = 0; i < 3; i++)
		{
			foreach(string scriptPos in completedTasks.Keys)
			{
				if(completedTasks[scriptPos] == false)
				{
					taskListGUI.GetChild(i).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().SetText(scriptPos);
				}
			}
		}
	}*/

	public void addTask(string task)
	{
		bool checkTask = false;
		foreach (string scriptTask in taskScript)
		{
			if(task == scriptTask)
			{
			   checkTask = true;
			}
		}

		if(checkTask == false)
		{
			taskScript.Add(task);
			completedTasks.Add(task, false);
			for (int i = 0; i < taskScript.Count; i++)
			{
				taskListPopUp.GetChild(1).GetChild(i).gameObject.GetComponent<TextMeshProUGUI>().SetText($"Task {i + 1}: {taskScript[i]}");
				taskListPopUp.GetChild(1).GetChild(i).gameObject.SetActive(true);
				taskListPopUp.GetChild(2).GetChild(i).gameObject.SetActive(true);
			}
		}
		
		if(task == binTask)
		{
			binTaskScript.startBinTask = true;
		}
		
		if(task == recycleTask)
		{
			binTaskScript.startRecycleTask = true;
		}
	}
	void dayComplete()
	{
		playerAudioSource.clip = dayCompleteSound;
		playerAudioSource.Play();
		
		foreach(RectTransform guiTask in taskPosition)
		{
			guiTask.gameObject.SetActive(false);
		}
		updateTasks = false;
		dayTasksComplete = true;
	}
	
	public void taskComplete(int taskNum)
	{
		playerAudioSource.clip = taskCompleteSound;
		playerAudioSource.Play();	
		completedTasks[taskScript[taskNum]] = true;
		completedTaskCount++;
		
		if(completedTasks[taskScript[taskNum]])
		{
			taskListPopUp.GetChild(2).GetChild(taskNum).GetChild(0).GetChild(0).gameObject.SetActive(true);
		}
		
		foreach(RectTransform taskPos in taskPosition)
		{	
			if(completedTasks[taskPos.GetChild(0).gameObject.GetComponent<TMP_Text>().text])
			{
				Animator tempAnim = guiTaskAnimator[taskPos.GetSiblingIndex()];
				tempAnim.SetTrigger("crossOut");
				StartCoroutine(startTaskUpdate(tempAnim));
			}
		}
	}
	
	IEnumerator startTaskUpdate(Animator anim)
	{
		updateTasks = false;
		yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).length * 1.3f);
		updateTasks = true;
	}
}
