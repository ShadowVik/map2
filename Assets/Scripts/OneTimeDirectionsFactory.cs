
using UnityEngine;
using Mapbox.Directions;
using System.Collections.Generic;
using System.Linq;
using Mapbox.Unity.Map;
using Mapbox.Utils;
using Mapbox.Unity.Utilities;
using Mapbox.Unity.MeshGeneration.Data;
using Mapbox.Unity.MeshGeneration.Modifiers;
using Mapbox.Unity;

public class OneTimeDirectionsFactory : MonoBehaviour
{
    [SerializeField]
    AbstractMap _map;

    [SerializeField]
    MeshModifier[] MeshModifiers;

    [SerializeField]
    Material[] _materials;

    private Directions _directions;

    List<GameObject> _directionsGOs = new List<GameObject>();

    protected virtual void Awake()
    {
        if (_map == null)
        {
            _map = FindObjectOfType<AbstractMap>();
        }
        _directions = MapboxAccess.Instance.Directions;

        // Initialize MeshModifiers
        foreach (var modifier in MeshModifiers)
        {
            modifier.Initialize();
        }
    }

    public void UpdateDirections(Transform userLocation, Transform destinationLocation)
    {
        ClearPreviousRoutes();
        Query(userLocation, destinationLocation);
    }

    private void ClearPreviousRoutes()
    {
        foreach (var go in _directionsGOs)
        {
            if (go != null)
            {
                Destroy(go);
            }
        }
        _directionsGOs.Clear();
    }

    void Query(Transform userLocation, Transform destinationLocation)
    {
        var wp = new Vector2d[2];
        wp[0] = userLocation.GetGeoPosition(_map.CenterMercator, _map.WorldRelativeScale);
        wp[1] = destinationLocation.GetGeoPosition(_map.CenterMercator, _map.WorldRelativeScale);
        
        var _directionResource = new DirectionResource(wp, RoutingProfile.Walking);
        _directionResource.Steps = true;

        // Add alternatives parameter to request alternative routes
        _directionResource.Alternatives = false;

        _directions.Query(_directionResource, HandleDirectionsResponse);
    }


    void HandleDirectionsResponse(DirectionsResponse response)
    {
        if (response == null || response.Routes == null || response.Routes.Count < 1)
        {
            return;
        }

        int routeIndex = 0;
        Debug.Log($"Total routes generated: {response.Routes.Count}"); // Debug statement to check the number of generated routes
        foreach (var route in response.Routes)
        {
            var meshData = new MeshData();
            var dat = new List<Vector3>();
            foreach (var point in route.Geometry)
            {
                dat.Add(Conversions.GeoToWorldPosition(point.x, point.y, _map.CenterMercator, _map.WorldRelativeScale).ToVector3xz());
            }

            var feat = new VectorFeatureUnity();
            feat.Points.Add(dat);

            foreach (MeshModifier mod in MeshModifiers.Where(x => x.Active))
            {
                mod.Run(feat, meshData, _map.WorldRelativeScale);
            }

            CreateGameObject(meshData, routeIndex);
            routeIndex++;

            // Get the first route from the response
            Route route1 = response.Routes[0];

            double distance = route1.Distance;
            double duration = route1.Duration;

            Debug.Log("Walking Distance: " + distance + " meters");
            Debug.Log("Walking Time: " + duration + " seconds");
        }
    }


    GameObject CreateGameObject(MeshData data, int routeIndex)
    {
        GameObject _directionsGO = new GameObject("direction waypoint " + routeIndex + " entity");
        var mesh = _directionsGO.AddComponent<MeshFilter>().mesh;
        mesh.subMeshCount = data.Triangles.Count;

        mesh.SetVertices(data.Vertices);
        int _counter = data.Triangles.Count;
        for (int i = 0; i < _counter; i++)
        {
            var triangle = data.Triangles[i];
            mesh.SetTriangles(triangle, i);
        }

        _counter = data.UV.Count;
        for (int i = 0; i < _counter; i++)
        {
            var uv = data.UV[i];
            mesh.SetUVs(i, uv);
        }

        mesh.RecalculateNormals();

        // Set material based on the routeIndex and corresponding material in the _materials array
        _directionsGO.AddComponent<MeshRenderer>().material = _materials[routeIndex % _materials.Length];
        _directionsGOs.Add(_directionsGO);

        return _directionsGO;
    }
}