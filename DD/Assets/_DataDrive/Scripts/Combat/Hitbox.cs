using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Hitbox : MonoBehaviour
{
    private Collider hitboxCollider;
    private GameObject owner;
    private DamageInfo damageInfo;

    private bool isActive;

    private readonly HashSet<IDamageable> registeredTargets =
        new HashSet<IDamageable>();

    public bool IsActive => isActive;

    private void Awake()
    {
        hitboxCollider = GetComponent<Collider>();
        hitboxCollider.isTrigger = true;

        Deactivate();
    }

    public void Activate(GameObject source, float damage)
    {
        owner = source;
        damageInfo = new DamageInfo(damage, source);

        registeredTargets.Clear();

        isActive = true;
        hitboxCollider.enabled = true;
    }

    public void Deactivate()
    {
        isActive = false;
        hitboxCollider.enabled = false;

        registeredTargets.Clear();
    }

    private void OnTriggerEnter(Collider other)
    {
        TryRegisterHit(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryRegisterHit(other);
    }

    private void TryRegisterHit(Collider other)
    {
        if (!isActive)
            return;

        if (owner != null &&
            other.transform.IsChildOf(owner.transform))
            return;

        if (!other.TryGetComponent<Hurtbox>(out var hurtbox))
            return;

        if (!hurtbox.CanReceiveDamage)
            return;

        IDamageable target = hurtbox.Damageable;

        if (!registeredTargets.Add(target))
            return;

        hurtbox.ReceiveDamage(damageInfo);
    }

    private void OnDisable()
    {
        Deactivate();
    }
}