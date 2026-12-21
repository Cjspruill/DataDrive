using System;
using UnityEngine;

[DisallowMultipleComponent]
public class PowerSystem : MonoBehaviour
{
    [Header("Power Settings")]
    [SerializeField, Min(1f)]
    private float maxPower = 100f;

    public float MaxPower => maxPower;
    public float CurrentPower { get; private set; }

    public float PowerPercentage =>
        CurrentPower / MaxPower;

    public bool HasPower => CurrentPower > 0f;
    public bool IsDepleted => CurrentPower <= 0f;

    public event Action<float, float> OnPowerChanged;
    public event Action OnPowerDepleted;
    public event Action OnPowerRestored;

    private void Awake()
    {
        Initialize(maxPower);
    }

    public void Initialize(float power)
    {
        maxPower = Mathf.Max(1f, power);
        CurrentPower = maxPower;

        NotifyPowerChanged();
    }

    public bool CanConsume(float amount)
    {
        return amount >= 0f &&
               HasPower &&
               CurrentPower >= amount;
    }

    public bool TryConsume(float amount)
    {
        if (!CanConsume(amount))
            return false;

        if (amount == 0f)
            return true;

        CurrentPower = Mathf.Max(
            0f,
            CurrentPower - amount
        );

        bool depleted = IsDepleted;

        NotifyPowerChanged();

        if (depleted)
            OnPowerDepleted?.Invoke();

        return true;
    }

    public void Restore(float amount)
    {
        if (amount <= 0f)
            return;

        bool wasDepleted = IsDepleted;
        float previousPower = CurrentPower;

        CurrentPower = Mathf.Min(
            maxPower,
            CurrentPower + amount
        );

        if (CurrentPower == previousPower)
            return;

        bool restored = wasDepleted && HasPower;

        NotifyPowerChanged();

        if (restored)
            OnPowerRestored?.Invoke();
    }

    private void NotifyPowerChanged()
    {
        OnPowerChanged?.Invoke(
            CurrentPower,
            MaxPower
        );
    }
}