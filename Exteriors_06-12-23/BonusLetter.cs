using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BonusLetter : MonoBehaviour
{
	public bool opened;
	[Space(5)]
	[SerializeField] TextAsset letterText;
	[SerializeField] GameObject letterGUI;

	[SerializeField] escMenu escMenu;
	
	AudioSource noteAudio;
	
	bool checkIfChanged;
	
	void Start()
	{
		checkIfChanged = false;
		letterGUI.SetActive(false);
		noteAudio = GetComponent<AudioSource>();
	}
	
	void Update()
	{
		if(checkIfChanged != opened)
		{
			checkIfChanged = opened;
			noteAudio.Play();
		}
		if(opened)
		{

            escMenu.gameObject.SetActive(false);
            letterGUI.SetActive(true);
			letterGUI.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = letterText.text;
		}
		else
		{
			letterGUI.SetActive(false);
			escMenu.gameObject.SetActive(true);
		}
	}
}
