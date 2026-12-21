using UnityEngine;
using System;

[CreateAssetMenu(
    fileName = "NewAttack",
    menuName = "Data Drive/Combat/Attack Data")]
public class AttackData : ScriptableObject
{
    public event Action<AttackData> OnAttackStarted;
    public event Action<AttackData> OnAttackCompleted;
    public event Action<AttackData> OnAttackRejected;
    public event Action<AttackData> OnAttackInterrupted;

    [Header("Identification")]
    [SerializeField] private string attackName;

    [Header("Damage")]
    [SerializeField, Min(0f)] private float damage = 10f;

    [Header("Resource Costs")]
    [SerializeField, Min(0f)] private float staminaCost = 10f;
    [SerializeField, Min(0f)] private float powerCost;
    [SerializeField, Min(0f)] private float durabilityCost;

    [Header("Timing")]
    [SerializeField, Min(0f)] private float cooldown = 0.5f;
    [SerializeField, Min(0.02f)] private float activeDuration = 0.2f;

    public string AttackName => attackName;
    public float Damage => damage;
    public float StaminaCost => staminaCost;
    public float PowerCost => powerCost;
    public float DurabilityCost => durabilityCost;
    public float Cooldown => cooldown;
    public float ActiveDuration => activeDuration;
}