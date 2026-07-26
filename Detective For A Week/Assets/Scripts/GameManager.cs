using UnityEngine;
using UnityEngine.InputSystem;
using Evo.UI;
using UnityEngine.SceneManagement;
using TMPro;
using Unity.VisualScripting;

public class GameManager : MonoBehaviour
{
    private PlayerMovement player;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Slider musicVolume;
    [SerializeField] private TMP_Text clueText;
    [SerializeField] private GameObject investigationCompleteTest;
    [SerializeField] private Countdown countdownTimer;
    private bool once = false;
    private int numberOfClues = 0;

    private void Awake()
    {
        player = FindAnyObjectByType<PlayerMovement>();
        resumeButton.onClick.AddListener(() =>
        {
            countdownTimer.StartTimer();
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
        clueText.text = "";
        clueText.text = "Clue : " + numberOfClues.ToString() + " / 5";
    }

    private void Start()
    {
        musicVolume.value = MusicManager.Instance.GetVolume();
        player.OnClueRead += Player_OnClueRead;
    }

    private void Player_OnClueRead(object sender, System.EventArgs e)
    {
        numberOfClues++;
        UpdateClues();
    }

    private void UpdateClues()
    {
        clueText.text = "";
        clueText.text = "Clue : " + numberOfClues.ToString() + " / 5";
    }

    public void SetVolume()
    {
        MusicManager.Instance.SetVolumeFromGame(musicVolume);
    }

    private void Update()
    {
        if(Keyboard.current.pKey.wasPressedThisFrame && !once)
        {
            countdownTimer.PauseTimer();
            Cursor.lockState = CursorLockMode.None;
            pausePanel.SetActive(true);
            once = true;
        }

        if(numberOfClues == 5)
        {
            countdownTimer.PauseTimer();
            investigationCompleteTest.SetActive(true);
            Invoke(nameof(InvokeQuizScene), 4f);
        }
    }

    private void InvokeQuizScene()
    {
        SceneManager.LoadScene(4);
    }

    public void InvokeNextScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

}
