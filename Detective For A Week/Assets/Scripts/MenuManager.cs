using UnityEngine;
using Evo.UI;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject titleScreen;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private Button playButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Button backButton;

    private void Awake()
    {
        playButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        });
        optionsButton.onClick.AddListener(() =>
        {
            titleScreen.SetActive(false);
            optionsPanel.SetActive(true);
        });
        exitButton.onClick.AddListener(() =>
        {
            Application.Quit();
        });
        backButton.onClick.AddListener(() =>
        {
            optionsPanel.SetActive(false);
            titleScreen.SetActive(true);
        });
    }
}
