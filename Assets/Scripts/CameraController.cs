using UnityEngine;
using UnityEngine.EventSystems;
using Mapbox.Unity.Map;

public class CameraController : MonoBehaviour
{
    [SerializeField]
    private AbstractMap _map;

    [SerializeField]
    private Transform _userLocationMarker;

    [SerializeField]
    private float _cameraHeight = 50f;

    [SerializeField]
    [Range(0.1f, 10f)]
    private float _cameraDragSpeed = 1f;

    [SerializeField]
    [Range(0.1f, 40f)]
    private float _cameraZoomSpeed = 1f;

    private Camera _camera;
    private Vector3 _dragStartPosition;
    private bool _dragStartedOverUI;

    private void Start()
    {
        _camera = Camera.main;
        UpdateCameraPosition();
    }

    private void Update()
    {
        // Camera dragging
        if (Input.GetMouseButtonDown(0))
        {
            _dragStartedOverUI = IsPointerOverUI();
            _dragStartPosition = Input.mousePosition;
        }
        else if (Input.GetMouseButton(0) && !_dragStartedOverUI)
        {
            Vector3 direction = _dragStartPosition - Input.mousePosition;
            _camera.transform.position += new Vector3(direction.x, 0, direction.y) * _cameraDragSpeed * Time.deltaTime;
            _dragStartPosition = Input.mousePosition;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            _dragStartedOverUI = false;
        }

        // Camera zooming
        float scrollDelta = Input.GetAxis("Mouse ScrollWheel");
        if (scrollDelta != 0)
        {
            _cameraHeight -= scrollDelta * _cameraZoomSpeed;
            _cameraHeight = Mathf.Clamp(_cameraHeight, 10f, 150f);
            UpdateCameraPosition();
        }
    }

    private void UpdateCameraPosition()
    {
        if (_userLocationMarker != null)
        {
            _camera.transform.position = new Vector3(
                _userLocationMarker.position.x,
                _userLocationMarker.position.y + _cameraHeight,
                _userLocationMarker.position.z
            );

            _camera.transform.rotation = Quaternion.Euler(90, 0, 0);
        }
    }

    private bool IsPointerOverUI()
    {
        // Check if the pointer is over a UI element using the EventSystem
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return true;
        }

        // If using a touch device, check if the touch is over a UI element
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            if (EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId))
            {
                return true;
            }
        }

        return false;
    }
}
