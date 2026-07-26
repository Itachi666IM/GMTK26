using UnityEngine;
using Evo.UI;
using TMPro;
using System;

public class QuizManager : MonoBehaviour
{
    [SerializeField] private TMP_Text questionText;
    [SerializeField] private RadioButtonGroup choices;
    [SerializeField] private string[] questions;
    [SerializeField] private TMP_Text choiceText1;
    [SerializeField] private TMP_Text choiceText2;
    [SerializeField] private TMP_Text choiceText3;
    [SerializeField] private int[] answers;
    [SerializeField] private Button answerButton;
    [SerializeField] private Button submitButton;

    [Serializable]
    public class ChoicesClass
    {
        public string choice1;
        public string choice2;
        public string choice3;
    }

    public ChoicesClass[] choicesForQuestions;

    private int index = 0;
    private string currentQuestion;

    private int numberOfCorrectAnswers;

    private void Awake()
    {
        currentQuestion = questions[index];
        questionText.text = "";
        questionText.text = currentQuestion;
        choiceText1.text = choicesForQuestions[index].choice1;
        choiceText2.text = choicesForQuestions[index].choice2;
        choiceText3.text = choicesForQuestions[index].choice3;
        answerButton.onClick.AddListener(() =>
        {
            if (choices.selectedIndex == answers[index])
            {
                numberOfCorrectAnswers++;
            }
            choices.DeselectAll();
            answerButton.gameObject.SetActive(false);
            NextSentence();
            choices.selectedIndex = -1;
        });
        submitButton.onClick.AddListener(() =>
        {
            if(numberOfCorrectAnswers == 3)
            {
                Debug.Log("You Win!");
            }
            else
            {
                Debug.Log("You Lose");
            }
        });
    }

    private void NextSentence()
    {
        if(index<questions.Length-1)
        {
            index++;
            currentQuestion = questions[index];
            questionText.text = "";
            questionText.text = currentQuestion;
            choiceText1.text = choicesForQuestions[index].choice1;
            choiceText2.text = choicesForQuestions[index].choice2;
            choiceText3.text = choicesForQuestions[index].choice3;
        }
        else
        {
            questionText.text = "";
            choiceText1.text = "";
            choiceText2.text = "";
            choiceText3.text = "";
            choices.gameObject.SetActive(false);
            Debug.Log("Answered All Questions");
            submitButton.gameObject.SetActive(true);
        }
    }

    public void SetAnswerButtonActive()
    {
        answerButton.gameObject.SetActive(true);
    }
}
