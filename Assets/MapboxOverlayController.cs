using System.Collections;
using UnityEngine;

public class MapboxOverlayController : MonoBehaviour
{
    public GameObject user; // Assign your user GameObject in the Inspector
    public GameObject map; // Assign your Mapbox map GameObject in the Inspector
    public Renderer overlayRenderer; // Assign the Renderer component of MapboxOverlay in the Inspector
    public int mapLayer = 9; // Set the layer for the map and its children (0-31)
    public float cutoutRadius = 0.1f; // Adjust the radius of the cutout
    public float edgeSmoothness = 0.05f; // Adjust the edge smoothness

    private Material overlayMaterial;

    void Start()
    {
        // Get the material from the Renderer component
        overlayMaterial = overlayRenderer.material;

        // Change the layer of the map GameObject and all its children
        SetLayerRecursive(map.transform, mapLayer);

        // Start the layer changing coroutine
        StartCoroutine(ChangeLayerEverySecond());
    }

    void Update()
    {
        // Convert the user's world position to the map's local position
        Vector3 userLocalPosition = map.transform.InverseTransformPoint(user.transform.position);

        // Set the material properties for the cutout
        overlayMaterial.SetVector("_CutoutCenter", new Vector4(userLocalPosition.x, userLocalPosition.z, 0, 0));
        overlayMaterial.SetFloat("_CutoutRadius", cutoutRadius);
        overlayMaterial.SetFloat("_EdgeSmoothness", edgeSmoothness);
    }

    private void SetLayerRecursive(Transform parent, int layer)
    {
        parent.gameObject.layer = layer;
        for (int i = 0; i < parent.childCount; i++)
        {
            SetLayerRecursive(parent.GetChild(i), layer);
        }
    }

    IEnumerator ChangeLayerEverySecond()
    {
        while (true)
        {
            // Change the map layer
            mapLayer = (mapLayer + 1) % 32;

            // Update the map and its children with the new layer
            SetLayerRecursive(map.transform, mapLayer);

            // Wait for 1 second
            yield return new WaitForSeconds(1);
        }
    }

    private void OnDestroy()
    {
        // Clean up the material to avoid memory leaks
        if (overlayMaterial != null)
        {
            Destroy(overlayMaterial);
        }
    }
}
