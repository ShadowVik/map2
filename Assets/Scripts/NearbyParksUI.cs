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
using Factories1;
using System.Security.Cryptography.X509Certificates;
using Mapbox.Directions;
using Mapbox.Unity;
using Mapbox.Unity.Utilities;
using Mapbox.Platform;
using UnityEditor.Search;
using Unity.VisualScripting;
using System;

public class NearbyParksUI : MonoBehaviour
{
    [SerializeField]
    private AbstractMap _map;

    [SerializeField]
    private Transform _userLocationMarker;

    [SerializeField]
    private Transform _parkLocationMarker;

    [SerializeField]
    private Button _showParksButton;

    [SerializeField]
    private Button _closeParksButton;

    [SerializeField]
    private Button TakeAPhotoButton;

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

    [SerializeField]
    private Factories1.Route _route;

    public OneTimeDirectionsFactory directionsFactory;

    [SerializeField]
    private GameObject User;

    [SerializeField]
    private GameObject Destination;


    private double distance;
    private double duration;

    private bool functionFinished = true;
    private Dictionary<string, Tuple<double, double>> distanceAndDuration = new Dictionary<string, Tuple<double, double>>();


    private void Start()
    {
        _showParksButton.onClick.AddListener(FetchNearbyParks);
        _closeParksButton.onClick.AddListener(ToggleParkListPanel);
        _directions = MapboxAccess.Instance.Directions;
        _parkListPanel.SetActive(false); // Set the panel to be invisible initially
    }

    public void SetRoute(Vector3 userLocation, Vector3 parkLocation)
    {
        _route.SetWaypoints(userLocation, parkLocation);
    }

    private void FetchNearbyParks()
    {
        _showParksButton.gameObject.SetActive(false);
        _closeParksButton.gameObject.SetActive(true);
        _parkListPanel.SetActive(true); // Make the panel visible before fetching parks
        StartCoroutine(FetchParksCoroutine());
    }

    private void ToggleParkListPanel()
    {
        _showParksButton.gameObject.SetActive(true);
        _closeParksButton.gameObject.SetActive(false);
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

    void Query(Transform userLocation, Transform destinationLocation, string placeName, Action callback)
    {
        var wp = new Vector2d[2];
        wp[0] = userLocation.GetGeoPosition(_map.CenterMercator, _map.WorldRelativeScale);
        wp[1] = destinationLocation.GetGeoPosition(_map.CenterMercator, _map.WorldRelativeScale);

        var _directionResource = new DirectionResource(wp, RoutingProfile.Walking);
        _directionResource.Steps = true;

        // Add alternatives parameter to request alternative routes
        _directionResource.Alternatives = false;

        _directions.Query(_directionResource, (DirectionsResponse response) => HandleDirectionsResponse(response, placeName, callback));
    }

    void HandleDirectionsResponse(DirectionsResponse response, string placeName, Action callback)
    {
        foreach (var route in response.Routes)
        {
            distance = route.Distance;
            duration = route.Duration;

            Debug.Log("NEW Walking Distance: " + distance + " meters");
            Debug.Log("NEEW Walking Time: " + duration + " seconds");

            // Add the values to the dictionary
            distanceAndDuration[placeName] = new Tuple<double, double>(distance, duration);
        }
        functionFinished = true;

        // Call the callback function once the data is processed
        callback?.Invoke();
    }


    private void UpdateParkList(ForwardGeocodeResponse geocode)
    {
        if (functionFinished)
        {
            functionFinished = false;
            Vector2d userLocation1 = new Vector2d(45.41667, 23.36667);
            /*Vector3 parkLocation3D = _map.GeoToWorldPosition(geocode.Features[0].Center);
            Transform myTransform = Destination.transform;
            // Modify the position of the game object
            myTransform.position = parkLocation3D;
            Query(_userLocationMarker, myTransform);*/
            ClearParkList();

            Vector2d userLocation = _map.WorldToGeoPosition(_userLocationMarker.position);

            foreach (var feature in geocode.Features)
            {
                /*Directions directions = MapboxAccess.Instance.Directions;
                MapboxDirections.Directions.DirectionsRequest directionsRequest = new DirectionsRequest
                {
                    Coordinates = new List<Vector2d>
                    {
                        startLocation,
                        endLocation
                    },
                    Profile = "walking" // Set the travel mode to "walking"
                };*/

                //var dist = Mapbox.Directions.Route.Distance{userLocation, parkCoordinates; };
                //var distance = feature.routes[0].distance;

                Vector3 parkLocation3D = _map.GeoToWorldPosition(feature.Center);
                Transform myTransform = _parkLocationMarker.transform;
                // Modify the position of the game object
                myTransform.position = parkLocation3D;
                Query(_userLocationMarker, myTransform, feature.PlaceName, () =>
                {

                    Vector2d parkCoordinates = new Vector2d(feature.Center.x, feature.Center.y);
                    double distanceInMeters = Vector2d.Distance(userLocation, parkCoordinates) * 1000;
                    Debug.Log(_userLocationMarker);
                    Debug.Log(myTransform);
                    Debug.Log("DISTANCE");
                    Debug.Log(distance);
                    Debug.Log(userLocation);
                    Debug.Log(parkCoordinates);
                    if (distanceInMeters <= _searchRadius) // Convert _searchRadius to meters
                    {
                        var parkItem = Instantiate(_parkListPrefab, _parkListContent);
                        parkItem.SetActive(true);

                        var parkName = parkItem.transform.Find("ParkName").GetComponent<TextMeshProUGUI>();
                        var parkDistance = parkItem.transform.Find("ParkDistance").GetComponent<TextMeshProUGUI>();
                        var parkTime = parkItem.transform.Find("ParkTime").GetComponent<TextMeshProUGUI>();
                        var parkButton = parkItem.GetComponent<Button>(); // Get the Button component

                        parkName.alignment = TextAlignmentOptions.Left;
                        parkDistance.alignment = TextAlignmentOptions.Left;
                        parkTime.alignment = TextAlignmentOptions.Left;

                        //idk
                        string placeName = feature.PlaceName;
                        string[] tokens = placeName.Split(',');
                        string placeNameWithoutCountry = tokens[0].Trim();

                        parkName.text = placeNameWithoutCountry;

                        Tuple<double, double> data = distanceAndDuration[feature.PlaceName];
                        double distance1 = data.Item1;
                        double duration1 = data.Item2;


                        double distanceInKilometers = distanceInMeters / 1000.0;
                        parkDistance.text = $"{distance1:0.00} m";

                        double walkingSpeed = 5.0; // Assume average walking speed of 5 km/h
                        double timeInHours = distanceInKilometers / walkingSpeed;
                        int timeInMinutes = Mathf.RoundToInt((float)(timeInHours * 60.0));

                        int durationInMinutes = (int)(duration1 / 60);
                        int remainingSeconds = (int)(duration1 % 60);

                        //parkTime.text = $"{durationInMinutes} sec";
                        parkTime.text = $"{durationInMinutes} min {remainingSeconds} sec";

                        parkButton.onClick.AddListener(() => OnParkItemClick(userLocation, parkCoordinates)); // Add a listener to call OnParkItemClick
                    }
                });
            }
        }
    }

    public void OnParkItemClick(Vector2d userLocation, Vector2d parkCoordinates)
    {
        Vector3 userLocation3D = _map.GeoToWorldPosition(userLocation);
        Vector3 parkLocation3D = _map.GeoToWorldPosition(parkCoordinates);
        Debug.Log(userLocation3D +"   "+ parkLocation3D);
        //SetRoute(userLocation3D, parkLocation3D);
        Transform myTransform = Destination.transform;
        // Modify the position of the game object
        myTransform.position = parkLocation3D;

        OneTimeDirectionsFactory directionsFactory = FindObjectOfType<OneTimeDirectionsFactory>();
        directionsFactory.UpdateDirections(User.transform, myTransform);

        _parkListPanel.SetActive(false);
        _showParksButton.gameObject.SetActive(true);
        _closeParksButton.gameObject.SetActive(false);
        TakeAPhotoButton.gameObject.SetActive(true);
    }

    private void ClearParkList()
    {
        foreach (Transform child in _parkListContent)
        {
            Destroy(child.gameObject);
        }
    }
}
