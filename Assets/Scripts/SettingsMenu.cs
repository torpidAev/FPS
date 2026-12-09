using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private AudioMixer mixer;

    private void Start()
    {
        RefreshSettings();
    }

    public void RefreshSettings()
    {
        volumeSlider.value = Settings.Volume;

        Apply();
    }

    public void Apply()
    {
        Settings.Volume = volumeSlider.value;

        mixer.SetFloat("Master", Mathf.Log10(Settings.Volume) * 20);
    }
}

