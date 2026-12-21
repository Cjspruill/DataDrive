using System;
using UnityEngine;

[DisallowMultipleComponent]
public class HealthSystem : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField, Min(1f)] private float maxHealth = 100f;

    public float MaxHealth => maxHealth;
    public float CurrentHealth { get; private set; }
    public float HealthPercentage => CurrentHealth / MaxHealth;
    public bool IsAlive => CurrentHealth > 0f;

    public event Action<float, float> OnHealthChanged;
    public event Action<float> OnDamageReceived;
    public event Action OnDefeated;

    private void Awake()
    {
        Initialize(maxHealth);
    }

    public void Initialize(float health)
    {
        maxHealth = Mathf.Max(1f, health);
        CurrentHealth = maxHealth;

        NotifyHealthChanged();
    }

    public void TakeDamage(float amount)
    {
        if (!IsAlive || amount <= 0f)
            return;

        float previousHealth = CurrentHealth;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);

        float actualDamage = previousHealth - CurrentHealth;
        bool defeated = !IsAlive;

        OnDamageReceived?.Invoke(actualDamage);

        NotifyHealthChanged();

        if (defeated)
            OnDefeated?.Invoke();
    }

    public void TakeDamage(DamageInfo damageInfo)
    {
        TakeDamage(damageInfo.Amount);
    }

    public void Heal(float amount)
    {
        if (!IsAlive || amount <= 0f)
            return;

        float previousHealth = CurrentHealth;

        CurrentHealth = Mathf.Min(
            maxHealth,
            CurrentHealth + amount
        );

        if (CurrentHealth != previousHealth)
            NotifyHealthChanged();
    }

    private void NotifyHealthChanged()
    {
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }
}