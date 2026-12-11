using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class volumeSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer musicMixer;
    [SerializeField] private Slider musicSlider;

    [SerializeField] private AudioMixer soundMixer;
    [SerializeField] private Slider soundSlider;

    private void Start()
    {
        musicSlider.value = 1;
        soundSlider.value = 1;
    }
    public void setMusicVolume()
    {
        float volume = musicSlider.value;
        musicMixer.SetFloat("musicParameter", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("musicVolume", volume);
    }

    private void loadMusicVolume()
    {
        musicSlider.value = PlayerPrefs.GetFloat("musicVolume");

        setMusicVolume();
    }

    public void setSoundVolume()
    {
        float volume = soundSlider.value;
        soundMixer.SetFloat("soundParameter", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("soundVolume", volume);
    }

    private void loadSoundVolume()
    {
        soundSlider.value = PlayerPrefs.GetFloat("soundVolume");

        setSoundVolume();
    }
}
