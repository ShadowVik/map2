using System.Collections.Generic;
using UnityEngine;

public class FogOfWarController : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float visibilityRadius = 10f;
    [SerializeField] private int numSegments = 50;

    private MeshFilter meshFilter;

    void Start()
    {
        meshFilter = GetComponent<MeshFilter>();
        meshFilter.mesh = new Mesh();
    }

    void Update()
    {
        UpdateFogMesh();
    }

    private void UpdateFogMesh()
    {
        Vector3[] vertices = new Vector3[numSegments + 1];
        int[] triangles = new int[numSegments * 3];

        vertices[0] = player.position;

        for (int i = 0; i < numSegments; i++)
        {
            float angle = 360f / numSegments * i * Mathf.Deg2Rad;
            Vector3 vertex = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * visibilityRadius;
            vertices[i + 1] = player.position + vertex;

            if (i > 0)
            {
                triangles[(i - 1) * 3] = 0;
                triangles[(i - 1) * 3 + 1] = i;
                triangles[(i - 1) * 3 + 2] = i + 1;
            }
        }

        triangles[(numSegments - 1) * 3] = 0;
        triangles[(numSegments - 1) * 3 + 1] = numSegments;
        triangles[(numSegments - 1) * 3 + 2] = 1;

        Mesh mesh = meshFilter.mesh;
        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
    }
}
