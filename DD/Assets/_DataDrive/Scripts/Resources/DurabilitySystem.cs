using System;
using UnityEngine;

[DisallowMultipleComponent]
public class DurabilitySystem : MonoBehaviour
{
    [Header("Durability Settings")]
    [SerializeField, Min(1f)]
    private float maxDurability = 100f;

    public float MaxDurability => maxDurability;
    public float CurrentDurability { get; private set; }

    public float DurabilityPercentage =>
        CurrentDurability / MaxDurability;

    public bool IsBroken => CurrentDurability <= 0f;
    public bool IsFunctional => CurrentDurability > 0f;

    public event Action<float, float> OnDurabilityChanged;
    public event Action OnBroken;
    public event Action OnRepaired;

    private void Awake()
    {
        Initialize(maxDurability, maxDurability);
    }

    public void Initialize(
        float maximum,
        float current)
    {
        maxDurability = Mathf.Max(1f, maximum);

        CurrentDurability = Mathf.Clamp(
            current,
            0f,
            maxDurability
        );

        NotifyDurabilityChanged();
    }

    public void Degrade(float amount)
    {
        if (IsBroken || amount <= 0f)
            return;

        CurrentDurability = Mathf.Max(
            0f,
            CurrentDurability - amount
        );

        bool broken = IsBroken;

        NotifyDurabilityChanged();

        if (broken)
            OnBroken?.Invoke();
    }

    public void Repair(float amount)
    {
        if (amount <= 0f)
            return;

        bool wasBroken = IsBroken;
        float previousDurability = CurrentDurability;

        CurrentDurability = Mathf.Min(
            maxDurability,
            CurrentDurability + amount
        );

        if (CurrentDurability == previousDurability)
            return;

        bool repaired = wasBroken && IsFunctional;

        NotifyDurabilityChanged();

        if (repaired)
            OnRepaired?.Invoke();
    }

    private void NotifyDurabilityChanged()
    {
        OnDurabilityChanged?.Invoke(
            CurrentDurability,
            MaxDurability
        );
    }
}