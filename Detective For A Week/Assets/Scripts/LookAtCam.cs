using UnityEngine;

public class LookAtCam : MonoBehaviour
{
    [SerializeField] private Transform camTransform;

    private void LateUpdate()
    {
        transform.forward = camTransform.forward;
    }
}
