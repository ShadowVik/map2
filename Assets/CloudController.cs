using System.Collections.Generic;
using UnityEngine;
using Mapbox.Unity.Map;
using Mapbox.Utils;

public class CloudController : MonoBehaviour
{
    [SerializeField]
    private AbstractMap _map;

    [SerializeField]
    private Material _cloudMaterial;

    [SerializeField]
    private Transform _userLocationMarker;

    [SerializeField]
    private int _numberOfClouds = 20;

    [SerializeField]
    private float _radiusInMeters = 100f;

    private List<GameObject> _clouds = new List<GameObject>();

    private void Start()
    {
        GenerateClouds();
    }

    private void GenerateClouds()
    {
        Vector3 userLocation = _userLocationMarker.transform.position;

        for (int i = 0; i < _numberOfClouds; i++)
        {
            Vector2 randomPointInCircle = Random.insideUnitCircle * _radiusInMeters;
            Vector3 cloudLocation = new Vector3(
                userLocation.x + randomPointInCircle.x,
                userLocation.y,
                userLocation.z + randomPointInCircle.y
            );

            GameObject cloudInstance = new GameObject("Cloud");
            MeshFilter meshFilter = cloudInstance.AddComponent<MeshFilter>();
            meshFilter.mesh = CreateQuadMesh();
            MeshRenderer meshRenderer = cloudInstance.AddComponent<MeshRenderer>();
            meshRenderer.material = _cloudMaterial;

            cloudInstance.transform.position = cloudLocation;
            cloudInstance.transform.SetParent(transform);

            _clouds.Add(cloudInstance);
        }
    }



    private Mesh CreateQuadMesh()
    {
        Mesh mesh = new Mesh();

        Vector3[] vertices = new Vector3[4]
        {
            new Vector3(-0.5f, 0, -0.5f),
            new Vector3(0.5f, 0, -0.5f),
            new Vector3(-0.5f, 0, 0.5f),
            new Vector3(0.5f, 0, 0.5f)
        };

        int[] triangles = new int[6]
        {
            0, 1, 2,
            1, 3, 2
        };

        Vector2[] uv = new Vector2[4]
        {
            new Vector2(0, 0),
            new Vector2(1, 0),
            new Vector2(0, 1),
            new Vector2(1, 1)
        };

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uv;

        return mesh;
    }
}
