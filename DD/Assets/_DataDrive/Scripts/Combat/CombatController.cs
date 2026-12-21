using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(HealthSystem))]
[RequireComponent(typeof(StaminaSystem))]
[RequireComponent(typeof(PowerSystem))]
public class CombatController : MonoBehaviour
{
    [Header("Attack Definitions")]
    [SerializeField] private AttackData lightAttack;
    [SerializeField] private AttackData heavyAttack;

    [Header("References")]
    [SerializeField] private Hitbox hitbox;

    private HealthSystem healthSystem;
    private StaminaSystem staminaSystem;
    private PowerSystem powerSystem;

    private Coroutine attackRoutine;
    private float nextAttackTime;

    public bool IsAttacking { get; private set; }
    public AttackData CurrentAttack { get; private set; }

    public bool CanAttack =>
        isActiveAndEnabled &&
        healthSystem.IsAlive &&
        !IsAttacking &&
        Time.time >= nextAttackTime;

    public event Action<AttackData> OnAttackStarted;
    public event Action<AttackData> OnAttackCompleted;
    public event Action<AttackData> OnAttackRejected;
    public event Action<AttackData> OnAttackInterrupted;

    private void Awake()
    {
        healthSystem = GetComponent<HealthSystem>();
        staminaSystem = GetComponent<StaminaSystem>();
        powerSystem = GetComponent<PowerSystem>();

        if (hitbox == null)
            hitbox = GetComponentInChildren<Hitbox>(true);
    }

    private void OnEnable()
    {
        healthSystem.OnDefeated += InterruptAttack;
    }

    private void OnDisable()
    {
        healthSystem.OnDefeated -= InterruptAttack;
        InterruptAttack();
    }

    public bool TryLightAttack()
    {
        return TryAttack(lightAttack);
    }

    public bool TryHeavyAttack()
    {
        return TryAttack(heavyAttack);
    }

    public bool TryAttack(AttackData attack)
    {
        if (!ValidateAttack(attack))
        {
            OnAttackRejected?.Invoke(attack);
            return false;
        }

        IsAttacking = true;
        CurrentAttack = attack;

        if (!staminaSystem.TryConsume(attack.StaminaCost))
        {
            ResetAttackState();
            OnAttackRejected?.Invoke(attack);
            return false;
        }

        if (attack.PowerCost > 0f &&
            !powerSystem.TryConsume(attack.PowerCost))
        {
            staminaSystem.Restore(attack.StaminaCost);

            ResetAttackState();
            OnAttackRejected?.Invoke(attack);
            return false;
        }

        nextAttackTime = Time.time +
            Mathf.Max(attack.Cooldown, attack.ActiveDuration);

        attackRoutine = StartCoroutine(ExecuteAttack(attack));

        OnAttackStarted?.Invoke(attack);

        return true;
    }

    private bool ValidateAttack(AttackData attack)
    {
        if (attack == null || hitbox == null || !CanAttack)
            return false;

        if (!staminaSystem.HasStamina(attack.StaminaCost))
            return false;

        if (attack.PowerCost > 0f &&
            !powerSystem.CanConsume(attack.PowerCost))
            return false;

        return true;
    }

    private IEnumerator ExecuteAttack(AttackData attack)
    {
        hitbox.Activate(gameObject, attack.Damage);

        yield return new WaitForSeconds(attack.ActiveDuration);

        hitbox.Deactivate();

        attackRoutine = null;

        ResetAttackState();

        OnAttackCompleted?.Invoke(attack);
    }

    public void InterruptAttack()
    {
        if (!IsAttacking)
            return;

        AttackData interruptedAttack = CurrentAttack;

        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
            attackRoutine = null;
        }

        if (hitbox != null)
            hitbox.Deactivate();

        ResetAttackState();

        OnAttackInterrupted?.Invoke(interruptedAttack);
    }

    private void ResetAttackState()
    {
        IsAttacking = false;
        CurrentAttack = null;
    }
}