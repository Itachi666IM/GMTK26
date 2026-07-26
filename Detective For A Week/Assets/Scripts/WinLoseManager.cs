using UnityEngine;
using Evo.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class WinLoseManager : MonoBehaviour
{
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private string[] dialogues;
    [SerializeField] private float typingSpeed;

    private string currentString;
    private int index = 0;

    private void Awake()
    {
        dialogueText.text = " ";
        currentString = dialogues[index];

        nextButton.onClick.AddListener(() =>
        {
            nextButton.gameObject.SetActive(false);
            NextSentence();
        });

        playButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene(0);
        });
        quitButton.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }

    private IEnumerator DisplayStringWordByWord()
    {
        foreach (char c in currentString)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
        nextButton.gameObject.SetActive(true);
        yield return new WaitForSeconds(typingSpeed);
    }

    private void Start()
    {
        StartCoroutine(DisplayStringWordByWord());
    }

    private void NextSentence()
    {
        dialogueText.text = "";
        if (index < dialogues.Length - 1)
        {
            index++;
            currentString = dialogues[index];
            StartCoroutine(DisplayStringWordByWord());
        }
        else
        {
            nextButton.gameObject.SetActive(false);
            playButton.gameObject.SetActive(true);
            quitButton.gameObject.SetActive(true);
        }
    }
}
