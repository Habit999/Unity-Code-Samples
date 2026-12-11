using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class escMenu : MonoBehaviour
{
	[SerializeField] AudioMixer soundMixer;
	[SerializeField] GameObject sliderOptions;
	Slider masterVolumeSlider;
	Slider musicVolumeSlider;
	Slider sfxVolumeSlider;
	
	itemInteraction interactionScript;
	
	Animator menuAnim;
	
	bool menuOpen;
	
	float masterLevel;
	float musicLevel;
	float sfxLevel;
	
	void Start()
	{
		menuOpen = false;
		menuAnim = GetComponent<Animator>();
		
		interactionScript = GameObject.FindWithTag("Player").GetComponent<itemInteraction>();
		
		masterVolumeSlider = sliderOptions.transform.GetChild(0).GetChild(1).gameObject.GetComponent<Slider>();
		musicVolumeSlider = sliderOptions.transform.GetChild(1).GetChild(1).gameObject.GetComponent<Slider>();
		sfxVolumeSlider = sliderOptions.transform.GetChild(2).GetChild(1).gameObject.GetComponent<Slider>();
		
		soundMixer.GetFloat("masterVolume", out masterLevel);
		soundMixer.GetFloat("musicVolume", out musicLevel);
		soundMixer.GetFloat("sfxVolume", out sfxLevel);
		
		masterVolumeSlider.value = (masterLevel + 80) / 100;
		musicVolumeSlider.value = (musicLevel + 80) / 100;
		sfxVolumeSlider.value = (sfxLevel + 80) / 100;
	}
	
	void Update()
	{
		masterLevel = (masterVolumeSlider.value * 100) - 80;
		musicLevel = (musicVolumeSlider.value * 100) - 80;
		sfxLevel = (sfxVolumeSlider.value * 100) - 80;
		
		soundMixer.SetFloat("masterVolume", masterLevel);
		soundMixer.SetFloat("musicVolume", musicLevel);
		soundMixer.SetFloat("sfxVolume", sfxLevel);
		
		if(interactionScript.canOpenMenu)
		{
			if(Input.GetKeyDown(KeyCode.Escape) && menuOpen == false)
			{
				GameObject player = GameObject.FindWithTag("Player");
				player.GetComponent<movement>().canMove = false;
				player.transform.GetChild(0).GetChild(0).gameObject.GetComponent<povCam>().canLook = false;
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
				
				menuOpen = true;
				menuAnim.SetBool("menuOpen", true);
			}
			else if(Input.GetKeyDown(KeyCode.Escape) && menuOpen)
			{
				GameObject player = GameObject.FindWithTag("Player");
				player.GetComponent<movement>().canMove = true;
				player.transform.GetChild(0).GetChild(0).gameObject.GetComponent<povCam>().canLook = true;
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
				
				menuOpen = false;
				menuAnim.SetBool("menuOpen", false);
				menuAnim.SetBool("optionsOpen", false);
			}
		}
	}
	
	public void Back(string animatorBool)
	{
		menuAnim.SetBool(animatorBool, false);
	}
	
	public void Options()
	{
		menuAnim.SetBool("optionsOpen", true);
	}
	
	public void Quit()
	{
		Application.Quit();
	}
}
