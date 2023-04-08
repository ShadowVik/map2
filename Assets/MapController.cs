using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mapbox.Unity.Map;
using Mapbox.Utils;
using Mapbox.Unity.Utilities;
using Mapbox.Geocoding;

public class MapController : MonoBehaviour
{
    [SerializeField]
    private AbstractMap _map;

    [SerializeField]
    private GameObject _userLocationMarker;

    [SerializeField]
    private GameObject _destinationMarker;

    [SerializeField]
    public Vector2d editorUserLocation; // Location input from the Unity Editor

    private Vector2d _userLocation;
    private Vector2d _destination;

    private void Start()
    {
        StartCoroutine(InitializeMap());
    }

    private IEnumerator InitializeMap()
    {
        // If running in the Unity Editor, use the editorUserLocation
#if UNITY_EDITOR
        _userLocation = editorUserLocation;
        _map.Initialize(_userLocation, _map.AbsoluteZoom);

        // Place the user location marker
        _userLocationMarker.transform.localPosition = _map.GeoToWorldPosition(_userLocation, false);
        _userLocationMarker.SetActive(true);
        yield break;
#endif

        // Ensure user's location service is enabled
        if (!Input.location.isEnabledByUser)
        {
            Debug.LogError("Location services are not enabled.");
            yield break;
        }

        // Start location service
        Input.location.Start();

        while (Input.location.status == LocationServiceStatus.Initializing)
        {
            yield return new WaitForSeconds(1f);
        }

        if (Input.location.status == LocationServiceStatus.Failed)
        {
            Debug.LogError("Unable to determine device location.");
            yield break;
        }

        _userLocation = new Vector2d(Input.location.lastData.latitude, Input.location.lastData.longitude);
        _map.Initialize(_userLocation, _map.AbsoluteZoom);

        // Place the user location marker
        _userLocationMarker.transform.localPosition = _map.GeoToWorldPosition(_userLocation, false);
        _userLocationMarker.SetActive(true);
    }

    public void SetDestination(Vector2d destination)
    {
        _destination = destination;

        // Place the destination marker
        _destinationMarker.transform.localPosition = _map.GeoToWorldPosition(_destination, false);
        _destinationMarker.SetActive(true);
    }
}
