using UnityEngine;
using Evo.UI;
public class VolumeSlider : MonoBehaviour
{
    private MusicManager musicManager;
    private Slider mySlider;
    private void Awake()
    {
        musicManager = FindAnyObjectByType<MusicManager>();
        mySlider = GetComponent<Slider>();
    }

    private void Start()
    {
        mySlider.value = musicManager.GetVolume();
    }

    public void ChangeMusicVolume()
    {
        musicManager.ChangeValueExternally(mySlider.value);
    }
}
