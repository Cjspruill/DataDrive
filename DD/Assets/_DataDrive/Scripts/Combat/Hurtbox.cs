using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Hurtbox : MonoBehaviour
{
    private IDamageable damageable;

    public IDamageable Damageable => damageable;

    public bool CanReceiveDamage =>
        damageable != null && damageable.IsAlive;

    private void Awake()
    {
        damageable = GetComponentInParent<IDamageable>();

        if (damageable == null)
        {
            Debug.LogWarning(
                $"{name}: No IDamageable found in hierarchy.",
                this);
        }
    }

    public bool ReceiveDamage(DamageInfo damageInfo)
    {
        if (!CanReceiveDamage)
            return false;

        damageable.TakeDamage(damageInfo);

        return true;
    }
}