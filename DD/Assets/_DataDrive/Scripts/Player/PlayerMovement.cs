
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputHandler))]
[RequireComponent(typeof(PlayerCamera))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float acceleration = 25f;
    [SerializeField] private float deceleration = 30f;
    [SerializeField] private float rotationSpeed = 720f;

    [Header("Gravity")]
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float groundedForce = -2f;

    private CharacterController characterController;
    private PlayerInputHandler inputHandler;
    private PlayerCamera playerCamera;

    private Vector3 horizontalVelocity;
    private float verticalVelocity;

    public Vector3 CurrentVelocity { get; private set; }
    public float CurrentSpeed => CurrentVelocity.magnitude;
    public bool IsMoving => CurrentSpeed > 0.05f;
    public bool IsGrounded => characterController.isGrounded;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        inputHandler = GetComponent<PlayerInputHandler>();
        playerCamera = GetComponent<PlayerCamera>();
    }


    public void TickMovement(float deltaTime, bool canMove)
    {
        Vector3 moveDirection = canMove
            ? GetMovementDirection()
            : Vector3.zero;

        if (!canMove)
        {
            horizontalVelocity = Vector3.zero;
        }

        UpdateHorizontalVelocity(moveDirection, deltaTime);
        UpdateRotation(moveDirection, deltaTime);
        UpdateGravity(deltaTime);
        ApplyMovement(deltaTime);
    }


    private Vector3 GetMovementDirection()
    {
        Vector2 input = Vector2.ClampMagnitude(
            inputHandler.MoveInput, 1f
        );

        return playerCamera.Forward * input.y
             + playerCamera.Right * input.x;
    }

    private void UpdateHorizontalVelocity(
        Vector3 direction, float deltaTime)
    {
        Vector3 targetVelocity = direction * moveSpeed;

        float rate = direction.sqrMagnitude > 0.0001f
            ? acceleration
            : deceleration;

        horizontalVelocity = Vector3.MoveTowards(
            horizontalVelocity,
            targetVelocity,
            rate * deltaTime
        );
    }

    private void UpdateRotation(
        Vector3 direction, float deltaTime)
    {
        if (direction.sqrMagnitude < 0.0001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * deltaTime
        );
    }

    private void UpdateGravity(float deltaTime)
    {
        if (IsGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = groundedForce;
        }
        else
        {
            verticalVelocity += gravity * deltaTime;
        }
    }

    private void ApplyMovement(float deltaTime)
    {
        Vector3 velocity = horizontalVelocity
                         + Vector3.up * verticalVelocity;

        characterController.Move(velocity * deltaTime);

        Vector3 actualVelocity = characterController.velocity;
        actualVelocity.y = 0f;

        CurrentVelocity = actualVelocity;
    }
}
