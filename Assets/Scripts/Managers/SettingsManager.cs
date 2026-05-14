using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    public AudioMixer mainMixer;

    [Header("UI Sliders")]
    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;

    void Start()
    {
        float master = PlayerPrefs.GetFloat("MasterValue", 0.75f);
        float music = PlayerPrefs.GetFloat("MusicValue", 0.75f);
        float sfx = PlayerPrefs.GetFloat("SFXValue", 0.75f);

        masterSlider.value = master;
        musicSlider.value = music;
        sfxSlider.value = sfx;

        SetMasterVolume(master);
        SetMusicVolume(music);
        SetSFXVolume(sfx);
    }

    public void SetMasterVolume(float value)
    {
        PlayerPrefs.SetFloat("MasterValue", value);
        mainMixer.SetFloat("MasterVol", Mathf.Log10(value) * 20);
    }

    public void SetMusicVolume(float value)
    {
        PlayerPrefs.SetFloat("MusicValue", value);
        mainMixer.SetFloat("MusicVol", Mathf.Log10(value) * 20);
    }

    public void SetSFXVolume(float value)
    {
        PlayerPrefs.SetFloat("SFXValue", value);
        mainMixer.SetFloat("SFXVol", Mathf.Log10(value) * 20);
    }

    public void SaveSettings()
    {
        PlayerPrefs.Save();
    }
}