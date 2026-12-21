using System;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(HealthSystem))]
[RequireComponent(typeof(StaminaSystem))]
[RequireComponent(typeof(PowerSystem))]
[RequireComponent(typeof(EnemyMovement))]
[RequireComponent(typeof(CombatController))]
[RequireComponent(typeof(EquipmentManager))]

public class EnemyController : MonoBehaviour
{
    public enum EnemyState
    {
        Idle,
        Chase,
        Attack,
        Dead
    }

    [Header("Configuration")]
    [SerializeField] private EnemyData enemyData;

    private HealthSystem healthSystem;
    private StaminaSystem staminaSystem;
    private PowerSystem powerSystem;
    private EnemyMovement movement;
    private CombatController combat;

    public EnemyData Data => enemyData;
    private EquipmentManager equipmentManager;
    public EquipmentManager Equipment => equipmentManager;

    public EnemyState CurrentState { get; private set; }
        = EnemyState.Idle;

    public bool IsInitialized { get; private set; }

    public bool IsAlive => healthSystem.IsAlive;

    public bool CanAct =>
        IsInitialized &&
        IsAlive &&
        CurrentState != EnemyState.Dead;

    public event Action<EnemyState> OnStateChanged;
    public event Action OnDefeated;

    private void Awake()
    {
        healthSystem = GetComponent<HealthSystem>();
        staminaSystem = GetComponent<StaminaSystem>();
        powerSystem = GetComponent<PowerSystem>();
        movement = GetComponent<EnemyMovement>();
        combat = GetComponent<CombatController>();
        equipmentManager = GetComponent<EquipmentManager>();
    }

    private void OnEnable()
    {
        healthSystem.OnDefeated += HandleDefeated;
    }

    private void OnDisable()
    {
        healthSystem.OnDefeated -= HandleDefeated;
    }

    private void Start()
    {
        Initialize();
    }

    private void Initialize()
    {
        if (IsInitialized)
            return;

        if (enemyData == null)
        {
            Debug.LogError(
                "EnemyController requires EnemyData.", this);

            return;
        }

        healthSystem.Initialize(enemyData.maxHealth);
        staminaSystem.Initialize(enemyData.maxStamina);
        powerSystem.Initialize(enemyData.maxPower);

        movement.Initialize(enemyData);

        IsInitialized = true;
    }

    public void SetState(EnemyState newState)
    {
        if (CurrentState == newState)
            return;

        if (CurrentState == EnemyState.Dead)
            return;

        if (!IsAlive && newState != EnemyState.Dead)
            return;

        CurrentState = newState;

        OnStateChanged?.Invoke(CurrentState);
    }

    private void HandleDefeated()
    {
        if (CurrentState == EnemyState.Dead)
            return;

        SetState(EnemyState.Dead);

        movement.Stop();
        combat.InterruptAttack();

        equipmentManager.DropAllEquipment();

        OnDefeated?.Invoke();
    }
}