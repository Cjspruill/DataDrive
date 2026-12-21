using System;
using UnityEngine;

[DisallowMultipleComponent]
public class StaminaSystem : MonoBehaviour
{
    [Header("Stamina Settings")]
    [SerializeField, Min(1f)]
    private float maxStamina = 100f;

    [Header("Regeneration Settings")]
    [SerializeField, Min(0f)]
    private float regenerationRate = 15f;

    [SerializeField, Min(0f)]
    private float regenerationDelay = 1.5f;

    private float regenerationTimer;

    public float MaxStamina => maxStamina;
    public float CurrentStamina { get; private set; }

    public float StaminaPercentage =>
        CurrentStamina / MaxStamina;

    public bool IsDepleted => CurrentStamina <= 0f;

    public event Action<float, float> OnStaminaChanged;

    private void Awake()
    {
        Initialize(maxStamina);
    }

    private void Update()
    {
        HandleRegeneration();
    }

    public void Initialize(float stamina)
    {
        maxStamina = Mathf.Max(1f, stamina);
        CurrentStamina = maxStamina;
        regenerationTimer = 0f;

        NotifyStaminaChanged();
    }

    public bool HasStamina(float amount)
    {
        return amount >= 0f &&
               CurrentStamina >= amount;
    }

    public bool TryConsume(float amount)
    {
        if (!HasStamina(amount))
            return false;

        if (amount == 0f)
            return true;

        CurrentStamina -= amount;
        regenerationTimer = regenerationDelay;

        NotifyStaminaChanged();

        return true;
    }

    public void Restore(float amount)
    {
        if (amount <= 0f)
            return;

        float previousStamina = CurrentStamina;

        CurrentStamina = Mathf.Min(
            maxStamina,
            CurrentStamina + amount
        );

        if (CurrentStamina != previousStamina)
            NotifyStaminaChanged();
    }

    private void HandleRegeneration()
    {
        if (regenerationTimer > 0f)
        {
            regenerationTimer -= Time.deltaTime;
            return;
        }

        if (CurrentStamina >= maxStamina)
            return;

        Restore(regenerationRate * Time.deltaTime);
    }

    private void NotifyStaminaChanged()
    {
        OnStaminaChanged?.Invoke(
            CurrentStamina,
            MaxStamina
        );
    }
}