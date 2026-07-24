using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class DrawOnPad : MonoBehaviour
{ 
    [SerializeField] private float lineThickness;
    [SerializeField] private float minDistance;
    [SerializeField] private GameObject emptyGamePrefab;
    [SerializeField] private GameObject parentTransform;
    private Mesh mesh;
    private Vector3 lastMousePosition;

    private void Update()
    {
        if(Mouse.current.leftButton.wasPressedThisFrame)
        {
            mesh = new Mesh();

            Vector3[] vertices = new Vector3[4];
            Vector2[] uv = new Vector2[4];
            int[] triangles = new int[6];

            vertices[0] = Mouse.current.position.value;
            vertices[1] = Mouse.current.position.value;
            vertices[2] = Mouse.current.position.value;
            vertices[3] = Mouse.current.position.value;

            uv[0] = Vector2.zero;
            uv[1] = Vector2.zero;
            uv[2] = Vector2.zero;
            uv[3] = Vector2.zero;

            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.MarkDynamic();

            GetComponent<MeshFilter>().mesh = mesh;

            lastMousePosition = Mouse.current.position.value;
        }
        if(Mouse.current.leftButton.isPressed)
        {
            if(Vector3.Distance(lastMousePosition, Mouse.current.position.value)>minDistance)
            {
                Vector3[] vertices = new Vector3[mesh.vertices.Length + 2];
                Vector2[] uv = new Vector2[mesh.uv.Length + 2];
                int[] triangles = new int[mesh.triangles.Length + 6];

                mesh.vertices.CopyTo(vertices, 0);
                mesh.uv.CopyTo(uv, 0);
                mesh.triangles.CopyTo(triangles, 0);

                int vIndex = vertices.Length - 4;
                int vIndex0 = vIndex + 0;
                int vIndex1 = vIndex + 1;
                int vIndex2 = vIndex + 2;
                int vIndex3 = vIndex + 3;

                Vector3 currentMousePosition = Mouse.current.position.value;
                Vector3 mouseForwardVector = (currentMousePosition - lastMousePosition).normalized;
                Vector3 normalVector = new Vector3(0, 0, -1f);
                Vector3 nextVectorUp = currentMousePosition + Vector3.Cross(mouseForwardVector, normalVector);
                Vector3 nextVectorDown = currentMousePosition + Vector3.Cross(mouseForwardVector, normalVector * -1f);

                vertices[vIndex2] = nextVectorUp;
                vertices[vIndex3] = nextVectorDown;

                uv[vIndex2] = Vector2.zero;
                uv[vIndex3] = Vector2.zero;

                int tIndex = triangles.Length - 6;
                triangles[tIndex + 0] = vIndex0;
                triangles[tIndex + 1] = vIndex2;
                triangles[tIndex + 2] = vIndex1;

                triangles[tIndex + 3] = vIndex1;
                triangles[tIndex + 4] = vIndex2;
                triangles[tIndex + 5] = vIndex3;

                mesh.vertices = vertices;
                mesh.uv = uv;
                mesh.triangles = triangles;

                lastMousePosition = Mouse.current.position.value;
            }
        }

        if(Mouse.current.leftButton.wasReleasedThisFrame)
        {
            GameObject instantiatedPrefab = Instantiate(emptyGamePrefab, parentTransform.transform);
            instantiatedPrefab.GetComponent<MeshFilter>().mesh = mesh;
        }

    }

}
