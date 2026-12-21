using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyController))]
[RequireComponent(typeof(EnemyMovement))]
[RequireComponent(typeof(CombatController))]
public class EnemyAI : MonoBehaviour
{
    [Header("Configuration")]
    private EnemyData enemyData => controller.Data;

    [Header("Target")]
    [SerializeField] private Transform target;

    private EnemyController controller;
    private EnemyMovement movement;
    private CombatController combat;

    private float nextAttackTime;

    private bool hasDetectedTarget;

    public Transform Target => target;

    public bool HasTarget => target != null;

    private void Awake()
    {
        controller = GetComponent<EnemyController>();
        movement = GetComponent<EnemyMovement>();
        combat = GetComponent<CombatController>();
    }

    private void Start()
    {
        if (enemyData == null)
        {
            Debug.LogError(
                "EnemyAI requires EnemyData.", this);

            enabled = false;
            return;
        }

        if (target == null)
        {
            GameObject player =
                GameObject.FindGameObjectWithTag("Player");

            if (player != null)
                SetTarget(player.transform);
        }
    }

    private void Update()
    {
        if (!controller.CanAct)
        {
            movement.Stop();
            return;
        }

        if (!HasTarget)
        {
            EnterIdle();
            return;
        }

        EvaluateTarget();
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        hasDetectedTarget = false;
    }

    public void ClearTarget()
    {
        target = null;
        hasDetectedTarget = false;

        EnterIdle();
    }

    private void EvaluateTarget()
    {
        float distance = Vector3.Distance(
            transform.position,
            target.position);

        float detectionThreshold = hasDetectedTarget
            ? enemyData.disengageRange
            : enemyData.detectionRange;

        if (distance > detectionThreshold)
        {
            hasDetectedTarget = false;
            EnterIdle();
            return;
        }

        hasDetectedTarget = true;

        if (combat.IsAttacking)
        {
            movement.Stop();
            return;
        }

        if (distance <= enemyData.attackRange)
        {
            EnterAttack();
        }
        else
        {
            EnterChase();
        }
    }

    private void EnterIdle()
    {
        controller.SetState(
            EnemyController.EnemyState.Idle);

        movement.Stop();
    }

    private void EnterChase()
    {
        controller.SetState(
            EnemyController.EnemyState.Chase);

        movement.MoveTo(target.position);
    }

    private void EnterAttack()
    {
        controller.SetState(
            EnemyController.EnemyState.Attack);

        movement.Stop();
        movement.FaceTarget(target.position);

        if (Time.time < nextAttackTime)
            return;

        if (!combat.CanAttack)
            return;

        if (combat.TryLightAttack())
        {
            nextAttackTime =
                Time.time + enemyData.attackCooldown;
        }
    }
}