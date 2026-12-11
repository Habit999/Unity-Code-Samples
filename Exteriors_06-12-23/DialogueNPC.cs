using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueNPC : MonoBehaviour
{
	[SerializeField] GameObject dialogueUI;
	[SerializeField] string dialogueHeader;
	[SerializeField] List<TextAsset> dialogue = new List<TextAsset>();
	
	int dialogueCount;
	bool inConversation;
	
	void Start()
	{
		inConversation = false;
		dialogueUI.SetActive(false);
	}
	
	void Update()
	{
		if(inConversation && Input.GetMouseButtonDown(0))
		{
			dialogueCount++;
			if(dialogueCount <= dialogue.Count - 1)
			{
				dialogueUI.transform.GetChild(2).gameObject.GetComponent<TextMeshProUGUI>().text = dialogue[dialogueCount].text;
			}
			else
			{
				GetComponent<EventsNPC>().ExitDialogue();
				dialogueUI.SetActive(false);
			}
		}
		else if(inConversation && Input.GetKeyDown(KeyCode.Escape))
		{
			dialogueUI.SetActive(false);
			GetComponent<EventsNPC>().ExitDialogue();
			inConversation = false;
		}
	}
	
	public void StartDialogue()
	{
		dialogueCount = 0;
		inConversation = true;
		dialogueUI.SetActive(true);
		dialogueUI.transform.GetChild(2).gameObject.GetComponent<TextMeshProUGUI>().text = dialogueHeader;
		dialogueUI.transform.GetChild(3).gameObject.GetComponent<TextMeshProUGUI>().text = dialogue[dialogueCount].text;
	}
}
