using UnityEngine;
using Evo.UI;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }
    private const string MUSIC_VOLUME = "Music_Volume";
    [SerializeField] private Slider volumeSlider;
    private AudioSource myAudio;

    private void Awake()
    {
        Instance = this;
        ManageSingleton();
        myAudio = GetComponent<AudioSource>();
        myAudio.volume = PlayerPrefs.GetFloat(MUSIC_VOLUME, 0.3f);
        volumeSlider.value = myAudio.volume;
    }

    private void ManageSingleton()
    {
        int instance = FindObjectsByType<MusicManager>(FindObjectsSortMode.None).Length;
        if(instance > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad (gameObject);
        }
    }

    public void SetVolume()
    {
        myAudio.volume = volumeSlider.value;
        PlayerPrefs.SetFloat(MUSIC_VOLUME, myAudio.volume);
    }

    public void SetVolumeFromGame(Slider pauseMenuSlider)
    {
        myAudio.volume = pauseMenuSlider.value;
        PlayerPrefs.SetFloat(MUSIC_VOLUME, pauseMenuSlider.value);
    }

    public float GetVolume()
    {
        return myAudio.volume;
    }
}
