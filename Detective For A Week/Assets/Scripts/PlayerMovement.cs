using UnityEngine;
using UnityEngine.InputSystem;
using Evo.UI;
using System;

public class PlayerMovement : MonoBehaviour
{
    public event EventHandler OnClueRead;
    private const string MOUSE_SENSITIVITY = "Mouse_Sensitivity";
    private CharacterController characterController;
    [SerializeField] InputActionReference playerMovement;
    [SerializeField] private float speed;
    [SerializeField] private float gravityControl;
    [SerializeField] private Slider mouseSensitivitySlider;
    [SerializeField] private float clueRadius;
    [SerializeField] private LayerMask objectsLayer;
    [SerializeField] private Button messageReadButton;
    [SerializeField] private GameObject messagePanel;
    private float mouseSensitivity;
    private Vector3 moveDirection;
    private Vector2 turnDirection;
    private InteractableObjects currentObject;
    private bool once = false;
    private bool isChecking = false;
    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        mouseSensitivity = PlayerPrefs.GetFloat(MOUSE_SENSITIVITY,0.5f);
        mouseSensitivitySlider.value = mouseSensitivity;
        messageReadButton.onClick.AddListener(() =>
        {
            OnClueRead?.Invoke(this, EventArgs.Empty);
            currentObject.gameObject.SetActive(false);
            currentObject = null;
            Cursor.lockState = CursorLockMode.Locked;
            messagePanel.SetActive(false);
            isChecking = false;
            once = false;
        });
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }
    private void Update()
    {
        if(!isChecking)
        {
            HandleMovement();
            HandleRotation();
            CheckForInteractableObjects();
            CheckForClue();
        }
      
    }

    private void HandleMovement()
    {
        Vector2 moveInputDir = playerMovement.action.ReadValue<Vector2>();
        moveDirection = transform.right * moveInputDir.x + transform.forward * moveInputDir.y;

        Vector3 velocity = new Vector3(0, 0, 0);
        velocity.y += gravityControl;
        characterController.Move(moveDirection * speed * Time.deltaTime);
        characterController.Move(velocity * Time.deltaTime);
    }

    private void HandleRotation()
    {
        turnDirection.x += Mouse.current.delta.ReadValue().x * mouseSensitivity;
        turnDirection.y += Mouse.current.delta.ReadValue().y * mouseSensitivity;
        transform.localRotation = Quaternion.Euler(-turnDirection.y, turnDirection.x, 0);
    }

    public void ChangeMouseSensitivity()
    {
        mouseSensitivity = mouseSensitivitySlider.value;
        PlayerPrefs.SetFloat(MOUSE_SENSITIVITY, mouseSensitivity);
    }

    private void CheckForInteractableObjects()
    {
        Collider[] hitArray = Physics.OverlapSphere(transform.position, clueRadius, objectsLayer);
        foreach(Collider c in hitArray)
        {
            currentObject = c.GetComponent<InteractableObjects>();
            currentObject.Interact();
            break;
        }
    }

    private void CheckForClue()
    {
        if(currentObject != null)
        {
            if(Vector3.Distance(transform.position, currentObject.transform.position)<=clueRadius)
            {
                if(Keyboard.current.eKey.wasPressedThisFrame && !once)
                {
                    isChecking = true;
                    once = true;
                    currentObject.RevealClue();
                }
            }
        }

    }
}
