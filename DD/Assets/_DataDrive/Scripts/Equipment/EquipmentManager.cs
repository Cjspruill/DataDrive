using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PowerSystem))]
public class EquipmentManager : MonoBehaviour
{
    public event Action<
        EquipmentSlotType,
        EquipmentInstance,
        EquipmentInstance> OnEquipmentChanged;

    [Header("Configuration")]
    [SerializeField] private Transform dropPoint;

    private PowerSystem powerSystem;

    private readonly Dictionary<
        EquipmentSlotType,
        EquipmentSlot> slots = new();

    private void Awake()
    {
        powerSystem = GetComponent<PowerSystem>();

        RegisterSlots();
    }

    private void RegisterSlots()
    {
        slots.Clear();

        EquipmentSlot[] discoveredSlots =
            GetComponentsInChildren<EquipmentSlot>(true);

        foreach (EquipmentSlot slot in discoveredSlots)
        {
            if (!slots.TryAdd(slot.SlotType, slot))
            {
                Debug.LogWarning(
                    $"Duplicate equipment slot: {slot.SlotType}",
                    this);
            }
        }
    }

    public EquipmentSlot GetSlot(EquipmentSlotType slotType)
    {
        slots.TryGetValue(slotType, out EquipmentSlot slot);

        return slot;
    }

    public EquipmentInstance GetEquipment(
        EquipmentSlotType slotType)
    {
        EquipmentSlot slot = GetSlot(slotType);

        return slot != null
            ? slot.CurrentEquipment
            : null;
    }

    public bool TryEquip(EquipmentInstance equipment)
    {
        if (equipment == null ||
            equipment.Data == null ||
            equipment.IsEquipped)
        {
            return false;
        }

        EquipmentSlotType slotType =
            equipment.Data.SlotType;

        EquipmentSlot slot = GetSlot(slotType);

        if (slot == null || !slot.IsCompatible(equipment))
            return false;

        EquipmentInstance previousEquipment =
            slot.CurrentEquipment;

        if (previousEquipment != null)
        {
            slot.Detach();
            previousEquipment.ClearOwner();
        }

        if (!slot.Attach(equipment))
        {
            // Restore the previous equipment if attachment fails.
            if (previousEquipment != null)
            {
                if (slot.Attach(previousEquipment))
                {
                    previousEquipment.AssignOwner(
                        gameObject,
                        powerSystem);
                }
                else
                {
                    PlaceDroppedEquipment(previousEquipment);

                    OnEquipmentChanged?.Invoke(
                        slotType,
                        previousEquipment,
                        null);
                }
            }

            return false;
        }

        equipment.AssignOwner(gameObject, powerSystem);

        if (previousEquipment != null)
            PlaceDroppedEquipment(previousEquipment);

        OnEquipmentChanged?.Invoke(
            slotType,
            previousEquipment,
            equipment);

        return true;
    }

    public bool TryUnequip(EquipmentSlotType slotType)
    {
        EquipmentSlot slot = GetSlot(slotType);

        if (slot == null || !slot.IsOccupied)
            return false;

        EquipmentInstance equipment = slot.Detach();

        equipment.ClearOwner();

        PlaceDroppedEquipment(equipment);

        OnEquipmentChanged?.Invoke(
            slotType,
            equipment,
            null);

        return true;
    }

    private void PlaceDroppedEquipment(
        EquipmentInstance equipment)
    {
        if (dropPoint != null)
        {
            equipment.transform.SetPositionAndRotation(
                dropPoint.position,
                dropPoint.rotation);
        }
        else
        {
            equipment.transform.position =
                transform.position + transform.forward;
        }
    }

    public void DropAllEquipment()
    {
        var slotTypes =
            new List<EquipmentSlotType>(slots.Keys);

        foreach (EquipmentSlotType slotType in slotTypes)
        {
            if (GetEquipment(slotType) == null)
                continue;

            TryUnequip(slotType);
        }
    }
}