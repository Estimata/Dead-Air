using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] private InputSystem_Actions _controls;

    private float _minZoom = 10f;
    private float _maxZoom = 20f;

    private void Awake() {
        _controls = new InputSystem_Actions();

        _controls.Camera.Zoom.performed += OnZoom;
    }

    private void OnZoom(InputAction.CallbackContext context) {
        if (GameState.CurrentState != GameState.State.Playing) return;
        
        float zoomValue = context.ReadValue<Vector2>().y;
        float newZoom = Mathf.Clamp(Camera.main.orthographicSize - zoomValue, _minZoom, _maxZoom);
        Camera.main.orthographicSize = newZoom;
    }

    private void OnEnable() {
        _controls.Camera.Enable();
    }

    private void OnDisable() {
        _controls.Camera.Disable();
    }
}
