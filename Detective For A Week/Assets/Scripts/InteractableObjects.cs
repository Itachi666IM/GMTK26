using UnityEngine;
using TMPro;

public class InteractableObjects : MonoBehaviour,IInteractable
{
    [SerializeField] private GameObject blinkingLight;
    [SerializeField] private string clue;
    [SerializeField] private TMP_Text clueText;
    [SerializeField] private GameObject messagePanel;
    public void Interact()
    {
        blinkingLight.SetActive(true);
    }

    public void RevealClue()
    {
        clueText.text = " ";
        clueText.text = clue;
        messagePanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
    }
}
