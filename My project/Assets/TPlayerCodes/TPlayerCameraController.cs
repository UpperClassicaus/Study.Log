using UnityEngine;
using UnityEngine.InputSystem;

public class TPlayerCameraController : MonoBehaviour
{
    [SerializeField] private Transform PlayerTransform;

    [SerializeField] private float _mouseSense = 0.06f;

    [SerializeField] private float _cameraMaxPitch = 50f;
    [SerializeField] private float _cameraMinPitch = -50f;

    private Vector2 mouseInput;
    private Vector2 cameraRotation;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Mouse.current != null)
        {
            mouseInput = Mouse.current.delta.ReadValue();
        }
        else
        {
            mouseInput = Vector2.zero;
        }
    }

    void LateUpdate()
    {
        cameraRotation += mouseInput * _mouseSense;

        cameraRotation.y = Mathf.Clamp(cameraRotation.y, _cameraMinPitch, _cameraMaxPitch);

        transform.localRotation = Quaternion.Euler(-cameraRotation.y, 0f, 0f);
        PlayerTransform.rotation = Quaternion.Euler(0f, cameraRotation.x, 0f);
    }
}
