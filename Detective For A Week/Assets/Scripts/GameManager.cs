using UnityEngine;
using UnityEngine.InputSystem;
using Evo.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Slider musicVolume;

    private bool once = false;

    private void Awake()
    {
        resumeButton.onClick.AddListener(() =>
        {
            Cursor.lockState = CursorLockMode.Locked;
            pausePanel.SetActive(false);
            once = false;
        });
        restartButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene("Menu");
        });
        exitButton.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }

    private void Start()
    {
        musicVolume.value = MusicManager.Instance.GetVolume();
    }

    public void SetVolume()
    {
        MusicManager.Instance.SetVolumeFromGame(musicVolume);
    }

    private void Update()
    {
        if(Keyboard.current.pKey.wasPressedThisFrame && !once)
        {
            Cursor.lockState = CursorLockMode.None;
            pausePanel.SetActive(true);
            once = true;
        }
    }
}
