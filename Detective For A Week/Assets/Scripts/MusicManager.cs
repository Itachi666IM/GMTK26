using UnityEngine;
using Evo.UI;

public class MusicManager : MonoBehaviour
{
    private const string MUSIC_VOLUME = "Music_Volume";
    private AudioSource myAudio;

    private void Awake()
    {
        myAudio = GetComponent<AudioSource>();
        myAudio.volume = PlayerPrefs.GetFloat(MUSIC_VOLUME, 0.3f);
        ManageSingleton();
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

    public float GetVolume()
    {
        return myAudio.volume;
    }

    public void ChangeValueExternally(float value)
    {
        myAudio.volume = value;
        PlayerPrefs.SetFloat(MUSIC_VOLUME, myAudio.volume);
    }
}
