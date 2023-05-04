using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudController : MonoBehaviour
{
    public GameObject cloudPrefab;
    public GameObject userLocation;
    public int cloudAmount = 100;
    public float xRange = 200f;
    public float yRange = 200f;
    public float minZ = 20f; // Minimum altitude for clouds
    public float maxZ = 100f; // Maximum altitude for clouds
    public float clearSpace = 50f;
    public float cloudDespawnDistance = 400f; // Distance from camera for cloud despawning

    private List<GameObject> clouds;

    void Start()
    {
        clouds = new List<GameObject>();
        GenerateClouds();
    }

    void Update()
    {
        UpdateClouds();
    }

    void GenerateClouds()
    {
        if (cloudPrefab == null || userLocation == null)
        {
            Debug.LogError("CloudController: Missing references for cloudPrefab or userLocation.");
            return;
        }

        for (int i = 0; i < cloudAmount; i++)
        {
            SpawnCloud();
        }
    }

    void UpdateClouds()
    {
        for (int i = clouds.Count - 1; i >= 0; i--)
        {
            if (Vector3.Distance(clouds[i].transform.position, Camera.main.transform.position) > cloudDespawnDistance)
            {
                Destroy(clouds[i]);
                clouds.RemoveAt(i);
                SpawnCloud();
            }
        }
    }

    void SpawnCloud()
    {
        Vector3 position = new Vector3(
            Random.Range(-xRange, xRange) + Camera.main.transform.position.x,
            Random.Range(minZ, maxZ),
            Random.Range(-yRange, yRange) + Camera.main.transform.position.z
        );

        // Check for clear space around user location
        while (Vector3.Distance(position, userLocation.transform.position) <= clearSpace)
        {
            position = new Vector3(
                Random.Range(-xRange, xRange) + Camera.main.transform.position.x,
                Random.Range(minZ, maxZ),
                Random.Range(-yRange, yRange) + Camera.main.transform.position.z
            );
        }

        GameObject newCloud = Instantiate(cloudPrefab, position, Quaternion.Euler(90f, 0f, 0f));
        newCloud.transform.parent = transform;
        clouds.Add(newCloud);
    }
}
