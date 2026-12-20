
using UnityEngine;

[RequireComponent(typeof(PlayerMovement))]
public class PlayerAnimation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;

    [Header("Animation Settings")]
    [SerializeField] private float speedDampTime = 0.1f;

    private PlayerMovement movement;

    private static readonly int SpeedHash =
        Animator.StringToHash("Speed");

    private static readonly int IsMovingHash =
        Animator.StringToHash("IsMoving");

    private static readonly int IsGroundedHash =
        Animator.StringToHash("IsGrounded");

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (animator == null)
        {
            Debug.LogWarning(
                "PlayerAnimation: Animator not assigned.",
                this
            );

            return;
        }

        animator.applyRootMotion = false;
    }

    public void TickAnimation(float deltaTime)
    {
        if (animator == null)
            return;

        animator.SetFloat(
            SpeedHash,
            movement.CurrentSpeed,
            speedDampTime,
            deltaTime
        );

        animator.SetBool(
            IsMovingHash,
            movement.IsMoving
        );

        animator.SetBool(
            IsGroundedHash,
            movement.IsGrounded
        );
    }
}
