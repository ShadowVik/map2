using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Mapbox.Unity.Map;
using Mapbox.Unity.Utilities;
using Mapbox.Utils;
using Mapbox.Geocoding;
using Mapbox.Directions;
using Mapbox.Unity;
using Mapbox.Json;
using TMPro;

public class NearbyParksUI : MonoBehaviour
{
    [SerializeField]
    private AbstractMap _map;

    [SerializeField]
    private Transform _userLocationMarker;

    [SerializeField]
    private Button _showParksButton;

    [SerializeField]
    private Button _closeParksButton;

    [SerializeField]
    private GameObject _parkListPrefab;

    [SerializeField]
    private Transform _parkListContent;

    [SerializeField]
    private GameObject _parkListPanel;

    [SerializeField]
    private float _searchRadius = 1000f;

    private Directions _directions;

    [SerializeField]
    private TextMeshProUGUI _text;

    private void Start()
    {
        _showParksButton.onClick.AddListener(FetchNearbyParks);
        _closeParksButton.onClick.AddListener(ToggleParkListPanel);
        _directions = MapboxAccess.Instance.Directions;
        _parkListPanel.SetActive(false); // Set the panel to be invisible initially
    }

    private void FetchNearbyParks()
    {
        _parkListPanel.SetActive(true); // Make the panel visible before fetching parks
        StartCoroutine(FetchParksCoroutine());
    }

    private void ToggleParkListPanel()
    {
        _parkListPanel.SetActive(!_parkListPanel.activeSelf);
    }

    private IEnumerator FetchParksCoroutine()
    {
        Vector2d userLocation = new Vector2d(45.41667, 23.36667);
        //Vector2d userLocation = _map.WorldToGeoPosition(_userLocationMarker.position);
        string url = $"https://api.mapbox.com/geocoding/v5/mapbox.places/park.json?proximity={userLocation.y},{userLocation.x}&radius={_searchRadius}&limit=10&access_token={MapboxAccess.Instance.Configuration.AccessToken}";

        using (var www = UnityEngine.Networking.UnityWebRequest.Get(url))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityEngine.Networking.UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error fetching parks: " + www.error);
                yield break;
            }

            var geocode = JsonConvert.DeserializeObject<ForwardGeocodeResponse>(www.downloadHandler.text);

            Debug.Log(userLocation);
            Debug.Log(_searchRadius);
            Debug.Log("starting");

            Debug.Log(geocode.Features);
            foreach (var feature in geocode.Features)
            {
                Debug.Log(feature.PlaceName);
            }
            UpdateParkList(geocode);
        }
    }

    private void UpdateParkList(ForwardGeocodeResponse geocode)
    {
        ClearParkList();

        Vector2d userLocation = _map.WorldToGeoPosition(_userLocationMarker.position);

        foreach (var feature in geocode.Features)
        {
            Vector2d parkCoordinates = new Vector2d(feature.Center.x, feature.Center.y);
            double distanceInMeters = Vector2d.Distance(userLocation, parkCoordinates) * 1000;
            if (distanceInMeters <= _searchRadius * 1000) // Convert _searchRadius to meters
            {
                var parkItem = Instantiate(_parkListPrefab, _parkListContent);
                parkItem.SetActive(true);

                var parkName = parkItem.transform.Find("ParkName").GetComponent<TextMeshProUGUI>();
                var parkDistance = parkItem.transform.Find("ParkDistance").GetComponent<TextMeshProUGUI>();
                var parkTime = parkItem.transform.Find("ParkTime").GetComponent<TextMeshProUGUI>();

                parkName.text = feature.PlaceName;

                double distanceInKilometers = distanceInMeters / 1000.0;
                parkDistance.text = $"{distanceInKilometers:0.00} km";

                double walkingSpeed = 5.0; // Assume average walking speed of 5 km/h
                double timeInHours = distanceInKilometers / walkingSpeed;
                int timeInMinutes = Mathf.RoundToInt((float)(timeInHours * 60.0));
                parkTime.text = $"{timeInMinutes} min";
            }
        }
    }




    private void ClearParkList()
    {
        foreach (Transform child in _parkListContent)
        {
            Destroy(child.gameObject);
        }
    }
}
