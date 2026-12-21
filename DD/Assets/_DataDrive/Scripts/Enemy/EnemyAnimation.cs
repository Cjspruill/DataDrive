using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyController))]
[RequireComponent(typeof(EnemyMovement))]
[RequireComponent(typeof(CombatController))]
public class EnemyAnimation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;

    private EnemyController controller;
    private EnemyMovement movement;
    private CombatController combat;

    private static readonly int SpeedHash =
        Animator.StringToHash("Speed");

    private static readonly int IsMovingHash =
        Animator.StringToHash("IsMoving");

    private static readonly int IsAttackingHash =
        Animator.StringToHash("IsAttacking");

    private static readonly int IsDeadHash =
        Animator.StringToHash("IsDead");

    private void Awake()
    {
        controller = GetComponent<EnemyController>();
        movement = GetComponent<EnemyMovement>();
        combat = GetComponent<CombatController>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    private void OnEnable()
    {
        controller.OnStateChanged += HandleStateChanged;
    }

    private void OnDisable()
    {
        controller.OnStateChanged -= HandleStateChanged;
    }

    private void Start()
    {
        if (animator == null)
            return;

        animator.applyRootMotion = false;

        HandleStateChanged(controller.CurrentState);
    }

    private void Update()
    {
        if (animator == null)
            return;

        if (!controller.CanAct)
            return;

        animator.SetFloat(
            SpeedHash,
            movement.CurrentSpeed);

        animator.SetBool(
            IsMovingHash,
            movement.IsMoving);

        animator.SetBool(
            IsAttackingHash,
            combat.IsAttacking);
    }

    private void HandleStateChanged(
        EnemyController.EnemyState state)
    {
        if (animator == null)
            return;

        bool isDead =
            state == EnemyController.EnemyState.Dead;

        animator.SetBool(IsDeadHash, isDead);

        if (isDead)
        {
            animator.SetFloat(SpeedHash, 0f);
            animator.SetBool(IsMovingHash, false);
            animator.SetBool(IsAttackingHash, false);
        }
    }
}