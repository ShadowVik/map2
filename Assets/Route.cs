namespace Factories1
{
	using UnityEngine;
	using Mapbox.Directions;
	using System.Collections.Generic;
	using System.Linq;
	using Mapbox.Unity.Map;
	using Mapbox.Unity.MeshGeneration.Data;
	using Mapbox.Unity.MeshGeneration.Modifiers;
	using Mapbox.Utils;
	using Mapbox.Unity.Utilities;
	using System.Collections;
    using Mapbox.Unity;

    public class Route : MonoBehaviour
	{
		[SerializeField]
		AbstractMap _map;

		public GameObject userLocationMarker;
		public GameObject parkLocationMarker;


		[SerializeField]
		MeshModifier[] MeshModifiers;
		[SerializeField]
		Material _material;

		private Vector3 _userLocation;
		private Vector3 _parkLocation;

		[SerializeField]
		[Range(1, 10)]
		private float UpdateFrequency = 2;

		private Directions _directions;
		private int _counter;

		GameObject _directionsGO;
		private bool _recalculateNext;

		protected virtual void Awake()
		{
			if (_map == null)
			{
				_map = FindObjectOfType<AbstractMap>();
				Debug.Log("searching");
			}
			_directions = MapboxAccess.Instance.Directions;
			Debug.Log("found");
		}

		public void Start()
		{
		}

		protected virtual void OnDestroy()
		{
			_map.OnInitialized -= Query;
			_map.OnUpdated -= Query;
		}

		void Query()
		{
			Debug.Log("query");
			var count = 2;
			var wp = new Vector2d[count];
			wp[0] = _userLocation.GetGeoPosition(_map.CenterMercator, _map.WorldRelativeScale);
			wp[1] = _parkLocation.GetGeoPosition(_map.CenterMercator, _map.WorldRelativeScale);
			var _directionResource = new DirectionResource(wp, RoutingProfile.Walking);
			_directionResource.Steps = true;
			_directions.Query(_directionResource, HandleDirectionsResponse);
		}

		void HandleDirectionsResponse(DirectionsResponse response)
		{
			Debug.Log(JsonUtility.ToJson(response, true));

			if (response == null || null == response.Routes || response.Routes.Count < 1)
			{
				Debug.LogError("No route found or response is empty.");
				return;
			}

			Debug.Log($"Route found with {response.Routes[0].Geometry.Count} points.");

			var meshData = new MeshData();
			var dat = new List<Vector3>();
			foreach (var point in response.Routes[0].Geometry)
			{
				var worldPos = Conversions.GeoToWorldPosition(point.x, point.y, _map.CenterMercator, _map.WorldRelativeScale).ToVector3xz();
				Debug.Log($"Converted point: {worldPos}");
				dat.Add(worldPos);
			}
			Debug.Log($"dat count: {dat.Count}");

			var feat = new VectorFeatureUnity();
            feat.Points.Add(dat);
            Debug.Log($"Number of points in feat: {feat.Points.Count}");
            foreach (var pointList in feat.Points)
            {
                foreach (var point in pointList)
                {
                    Debug.Log($"Point: {point}");
                }
            }

            foreach (MeshModifier mod in MeshModifiers.Where(x => x.Active))
            {
				Debug.Log($"Modifier {mod.GetType().Name} is {(mod.Active ? "active" : "inactive")}");

				Debug.Log($"Mesh data before applying modifier {mod.GetType().Name}: {meshData.Vertices.Count} vertices, {meshData.Triangles.Count} submeshes");
				mod.Run(feat, meshData, _map.WorldRelativeScale);
				Debug.Log($"Mesh data after applying modifier {mod.GetType().Name}: {meshData.Vertices.Count} vertices, {meshData.Triangles.Count} submeshes");
				for (int i = 0; i < meshData.Triangles.Count; i++)
				{
					Debug.Log($"Triangles in submesh {i}: {meshData.Triangles[i].Count}");
					for (int j = 0; j < meshData.Triangles[i].Count; j += 3)
					{
						Debug.Log($"Triangle {j / 3} indices: {meshData.Triangles[i][j]}, {meshData.Triangles[i][j + 1]}, {meshData.Triangles[i][j + 2]}");
					}
				}


			}

			/*meshData.Vertices = dat;
			List<int> triangles = new List<int>();
			for (int i = 0; i < dat.Count - 2; i += 2)
			{
				triangles.Add(i);
				triangles.Add(i + 1);
				triangles.Add(i + 2);

				triangles.Add(i + 1);
				triangles.Add(i + 3);
				triangles.Add(i + 2);
			}
			meshData.Triangles.Add(triangles);
*/
			Debug.Log("qwe");
			Debug.Log(meshData.Triangles.Count);

			Debug.Log($"Total vertices: {meshData.Vertices.Count}");
			for (int i = 0; i < meshData.Triangles.Count; i++)
			{
				Debug.Log($"Triangles in submesh {i}: {meshData.Triangles[i].Count}");
				for (int j = 0; j < meshData.Triangles[i].Count; j += 3)
				{
					Debug.Log($"Triangle {j / 3} indices: {meshData.Triangles[i][j]}, {meshData.Triangles[i][j + 1]}, {meshData.Triangles[i][j + 2]}");
				}
			}

			CreateGameObject(meshData);
		}

		GameObject CreateGameObject(MeshData data)
		{
			Debug.Log("asd");
			Debug.Log(data.Triangles.Count);
			Debug.Log($"Total vertices: {data.Vertices.Count}");
			for (int i = 0; i < data.Triangles.Count; i++)
			{
				Debug.Log($"Triangles in submesh {i}: {data.Triangles[i].Count}");
				for (int j = 0; j < data.Triangles[i].Count; j += 3)
				{
					Debug.Log($"Triangle {j / 3} indices: {data.Triangles[i][j]}, {data.Triangles[i][j + 1]}, {data.Triangles[i][j + 2]}");
				}
			}
			if (_directionsGO != null)
			{
				_directionsGO.Destroy();
			}
			_directionsGO = new GameObject("direction waypoint " + " entity");
			var mesh = _directionsGO.AddComponent<MeshFilter>().mesh;
			mesh.subMeshCount = data.Triangles.Count;

			mesh.SetVertices(data.Vertices);
			_counter = data.Triangles.Count;
			Debug.Log(_counter);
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

			_directionsGO.AddComponent<MeshRenderer>().material = _material;
			Debug.Log($"Mesh Data: {data.Vertices.Count} vertices, {data.Triangles[0].Count} triangles");

			Debug.Log($"Total vertices: {data.Vertices.Count}");
			for (int i = 0; i < _counter; i++)
			{
				Debug.Log($"Triangles in submesh {i}: {data.Triangles[i].Count}");
			}

			return _directionsGO;
		}

		public void SetWaypoints(Vector3 userLocation, Vector3 parkLocation)
		{
			_userLocation = userLocation;
			_parkLocation = parkLocation;
			userLocationMarker.transform.position = _userLocation;
			parkLocationMarker.transform.position = _parkLocation;
			Query();
		}
	}

}

/*using UnityEngine;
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
    Material _material;

    [SerializeField]
    Transform[] _waypoints;

    private Directions _directions;

    GameObject _directionsGO;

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

    public void UpdateDirections()
    {
        Query();
    }

    void Query()
    {
        var count = _waypoints.Length;
        var wp = new Vector2d[count];
        for (int i = 0; i < count; i++)
        {
            wp[i] = _waypoints[i].GetGeoPosition(_map.CenterMercator, _map.WorldRelativeScale);
        }
        var _directionResource = new DirectionResource(wp, RoutingProfile.Driving);
        _directionResource.Steps = true;
        _directions.Query(_directionResource, HandleDirectionsResponse);
    }

    void HandleDirectionsResponse(DirectionsResponse response)
    {
        if (response == null || null == response.Routes || response.Routes.Count < 1)
        {
            return;
        }

        var meshData = new MeshData();
        var dat = new List<Vector3>();
        foreach (var point in response.Routes[0].Geometry)
        {
            dat.Add(Conversions.GeoToWorldPosition(point.x, point.y, _map.CenterMercator, _map.WorldRelativeScale).ToVector3xz());
        }

        var feat = new VectorFeatureUnity();
        feat.Points.Add(dat);

        foreach (MeshModifier mod in MeshModifiers.Where(x => x.Active))
        {
            mod.Run(feat, meshData, _map.WorldRelativeScale);
        }

        CreateGameObject(meshData);
    }

    GameObject CreateGameObject(MeshData data)
    {
        if (_directionsGO != null)
        {
            _directionsGO.Destroy();
        }
        _directionsGO = new GameObject("direction waypoint " + " entity");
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
        _directionsGO.AddComponent<MeshRenderer>().material = _material;
        return _directionsGO;
    }
}
*/
