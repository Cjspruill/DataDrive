
using UnityEngine;

[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraTarget;

    [Header("Position")]
    [SerializeField] private float targetHeight = 1.5f;

    [Header("Sensitivity")]
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float stickSensitivity = 180f;

    [Header("Rotation Limits")]
    [SerializeField] private float minPitch = -40f;
    [SerializeField] private float maxPitch = 70f;

    private PlayerInputHandler inputHandler;

    private float yaw;
    private float pitch;

    public Vector3 Forward =>
        Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;

    public Vector3 Right =>
        Quaternion.Euler(0f, yaw, 0f) * Vector3.right;

    private void Awake()
    {
        inputHandler = GetComponent<PlayerInputHandler>();

        yaw = transform.eulerAngles.y;
        pitch = 15f;
    }



    public void TickRotation(float deltaTime)
    {
        Vector2 lookInput = inputHandler.LookInput;

        float sensitivity = inputHandler.IsMouseLook
            ? mouseSensitivity
            : stickSensitivity * deltaTime;

        yaw += lookInput.x * sensitivity;
        pitch -= lookInput.y * sensitivity;

        yaw = Mathf.Repeat(yaw, 360f);
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }



    public void SyncTarget()
    {
        cameraTarget.SetPositionAndRotation(
            transform.position + Vector3.up * targetHeight,
            Quaternion.Euler(pitch, yaw, 0f)
        );
    }

}
