using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using StarterAssets;

public class WeaponZoom : MonoBehaviour
{
    [SerializeField] CinemachineCamera fpsCamera;
    [SerializeField] FirstPersonController fpsController;

    [SerializeField] float zoomedOutFOV = 70f;
    [SerializeField] float zoomedInFOV = 20f;
    [SerializeField] float zoomedOutSensitivity = 1f;
    [SerializeField] float zoomedInSensitivity = 0.4f;

    InputAction zoomAction;
    bool zoomedInToggle = false;

    void Awake()
    {
        zoomAction = new InputAction("Zoom", InputActionType.Button);
        zoomAction.AddBinding("<Mouse>/rightButton");
        zoomAction.AddBinding("<Gamepad>/leftTrigger");
    }

    void OnEnable()
    {
        zoomAction.Enable();
    }

    void OnDisable()
    {
        zoomAction.Disable();
        SetZoom(false);
    }

    void OnDestroy()
    {
        zoomAction.Dispose();
    }

    void Update()
    {
        if (zoomAction.WasPressedThisFrame())
        {
            SetZoom(!zoomedInToggle);
        }
    }

    private void SetZoom(bool zoomedIn)
    {
        zoomedInToggle = zoomedIn;

        if (fpsCamera != null)
        {
            fpsCamera.Lens.FieldOfView = zoomedIn ? zoomedInFOV : zoomedOutFOV;
        }
        if (fpsController != null)
        {
            fpsController.RotationSpeed = zoomedIn ? zoomedInSensitivity : zoomedOutSensitivity;
        }
    }
}