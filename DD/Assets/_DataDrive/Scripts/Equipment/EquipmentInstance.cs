using System;
using UnityEngine;

[RequireComponent(typeof(DurabilitySystem))]
public class EquipmentInstance : MonoBehaviour
{
    [Header("Definition")]
    [SerializeField] private EquipmentData equipmentData;

    private DurabilitySystem durabilitySystem;
    private PowerSystem ownerPowerSystem;

    public string InstanceID { get; private set; }

    public GameObject Owner { get; private set; }

    public EquipmentData Data => equipmentData;

    public DurabilitySystem Durability => durabilitySystem;

    public bool IsEquipped => Owner != null;

    public bool IsOperational =>
        equipmentData != null &&
        IsEquipped &&
        durabilitySystem != null &&
        durabilitySystem.IsFunctional &&
        (
            !equipmentData.RequiresPower ||
            (ownerPowerSystem != null &&
             ownerPowerSystem.HasPower)
        );

    private void Awake()
    {
        durabilitySystem = GetComponent<DurabilitySystem>();

        InstanceID = Guid.NewGuid().ToString();
    }

    private void Start()
    {
        if (equipmentData == null)
        {
            Debug.LogError(
                $"EquipmentData missing on {gameObject.name}",
                this);

            return;
        }

        durabilitySystem.Initialize(
            equipmentData.MaxDurability,
            equipmentData.MaxDurability);
    }

    internal void AssignOwner(
        GameObject owner,
        PowerSystem powerSystem)
    {
        Owner = owner;
        ownerPowerSystem = powerSystem;
    }

    internal void ClearOwner()
    {
        Owner = null;
        ownerPowerSystem = null;
    }
}