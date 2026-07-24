using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController characterController;
    [SerializeField] InputActionReference playerMovement;
    [SerializeField] private float speed;
    [SerializeField] private float gravityControl;
    [SerializeField] private float mouseSensitivity;
    [SerializeField] private GameObject notePad;
    [SerializeField] private GameObject spotLight;
    private Vector3 moveDirection;
    private Vector2 turnDirection;
    private bool isWriting = false;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if(!isWriting)
        {
            HandleMovement();
            HandleRotation();
        }
        if(Keyboard.current.eKey.wasPressedThisFrame)
        {
            ToggleWriting();
        }
    }

    private void ToggleWriting()
    {
        if(isWriting)
        {
            isWriting = false;
            notePad.SetActive(false);
            spotLight.SetActive(false);
        }
        else
        {
            isWriting = true;
            notePad.SetActive(true);
            spotLight.SetActive(true);
        }
    }

    private void HandleMovement()
    {
        Vector2 moveInputDir = playerMovement.action.ReadValue<Vector2>();
        moveDirection = transform.right * moveInputDir.x + transform.forward * moveInputDir.y;

        Vector3 velocity = new Vector3(0, 0, 0);
        velocity.y += gravityControl * Time.deltaTime;
        characterController.Move(moveDirection * speed * Time.deltaTime);
        characterController.Move(velocity * Time.deltaTime);
    }

    private void HandleRotation()
    {
        turnDirection.x += Mouse.current.delta.ReadValue().x * mouseSensitivity;
        turnDirection.y += Mouse.current.delta.ReadValue().y * mouseSensitivity;
        transform.localRotation = Quaternion.Euler(-turnDirection.y, turnDirection.x, 0);
    }
}
