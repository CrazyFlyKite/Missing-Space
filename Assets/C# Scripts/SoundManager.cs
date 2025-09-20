using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
    public Toggle toggle;
    public Image buttonImage;

    public AudioMixerGroup musicMixer;
    public AudioMixerGroup masterMixer;

    [Header("Sprites")]

    public Sprite onSprite;
    public Sprite offSprite;

    private void Awake()
    {
        if (!PlayerPrefs.HasKey("music"))
            PlayerPrefs.SetInt("music", 1);

        if (!PlayerPrefs.HasKey("volume"))
            PlayerPrefs.SetInt("volume", 0);
    }

    private void Start()
    {
        if (PlayerPrefs.GetInt("music") == 1)
        {
            musicMixer.audioMixer.SetFloat("MusicVolume", 0);
            buttonImage.sprite = onSprite;
        }
        else if (PlayerPrefs.GetInt("music") == 0)
        {
            musicMixer.audioMixer.SetFloat("MusicVolume", -80);
            buttonImage.sprite = offSprite;
        }

        masterMixer.audioMixer.SetFloat("MasterVolume", PlayerPrefs.GetInt("volume"));
    }

    public void OnToggle(bool state)
    {
        if (state)
            PlayerPrefs.SetInt("music", 1);
        else
            PlayerPrefs.SetInt("music", 0);


        if (PlayerPrefs.GetInt("music") == 1)
        {
            musicMixer.audioMixer.SetFloat("MusicVolume", 0);
            buttonImage.sprite = onSprite;
        }
        else if (PlayerPrefs.GetInt("music") == 0)
        {
            musicMixer.audioMixer.SetFloat("MusicVolume", -80);
            buttonImage.sprite = offSprite;
        }
    }

    public void OnSlider(float value)
    {
        PlayerPrefs.SetFloat("volume", value);
        masterMixer.audioMixer.SetFloat("MasterVolume", PlayerPrefs.GetFloat("volume"));
    }
}
