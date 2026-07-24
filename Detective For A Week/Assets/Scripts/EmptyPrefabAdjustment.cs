using UnityEngine;

public class EmptyPrefabAdjustment : MonoBehaviour
{
    [SerializeField] private Vector3 pos;
    [SerializeField] private Quaternion rot;
    [SerializeField] private float localScalePar;

    private void Start()
    {
        transform.position = pos;
        transform.rotation = rot;
        transform.localScale = new Vector3(localScalePar, localScalePar, localScalePar);
    }
}
