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
        myAudio = GetComponent<AudioSource>();
        myAudio.volume = PlayerPrefs.GetFloat(MUSIC_VOLUME, 0.3f);
        volumeSlider.value = myAudio.volume;
        DontDestroyOnLoad(gameObject);
    }

    public void SetVolume()
    {
        myAudio.volume = volumeSlider.value;
        PlayerPrefs.SetFloat(MUSIC_VOLUME, myAudio.volume);
    }
}
