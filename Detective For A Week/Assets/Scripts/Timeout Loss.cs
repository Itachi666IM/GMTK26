using UnityEngine;
using Evo.UI;
using UnityEngine.SceneManagement;

public class TimeoutLoss : MonoBehaviour
{
    [SerializeField] private Button replayButton;
    [SerializeField] private Button exitButton;

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.None;
        replayButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene(2);
        });
        exitButton.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }
}
