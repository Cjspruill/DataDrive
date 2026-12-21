using UnityEngine;

public class EquipmentTest : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EquipmentManager equipmentManager;

    [SerializeField] private EquipmentInstance equipmentA;
    [SerializeField] private EquipmentInstance equipmentB;
    [SerializeField] private EquipmentInstance incompatibleEquipment;
    [SerializeField] private EquipmentInstance unpoweredEquipment;

    [Header("Testing Settings")]
    [SerializeField, Min(0f)]
    private float durabilityReduction = 50f;

    private int equipmentChangeCount;

    private PowerSystem Power =>
        equipmentManager != null
            ? equipmentManager.GetComponent<PowerSystem>()
            : null;

    private bool CanTest =>
        Application.isPlaying &&
        equipmentManager != null;

    private void OnEnable()
    {
        if (equipmentManager != null)
        {
            equipmentManager.OnEquipmentChanged +=
                HandleEquipmentChanged;
        }
    }

    private void OnDisable()
    {
        if (equipmentManager != null)
        {
            equipmentManager.OnEquipmentChanged -=
                HandleEquipmentChanged;
        }
    }

    #region Equipment Transactions

    [ContextMenu("Equipment/Equip A")]
    public void EquipA()
    {
        TestEquip(equipmentA);
    }

    [ContextMenu("Equipment/Equip B")]
    public void EquipB()
    {
        TestEquip(equipmentB);
    }

    [ContextMenu("Equipment/Equip Incompatible")]
    public void EquipIncompatible()
    {
        TestEquip(incompatibleEquipment);
    }

    [ContextMenu("Equipment/Equip Unpowered")]
    public void EquipUnpowered()
    {
        TestEquip(unpoweredEquipment);
    }

    [ContextMenu("Equipment/Unequip Right Arm")]
    public void UnequipRightArm()
    {
        if (!CanTest)
            return;

        bool result = equipmentManager.TryUnequip(
            EquipmentSlotType.RightArm);

        Debug.Log($"Unequip result: {result}");
    }

    private void TestEquip(EquipmentInstance equipment)
    {
        if (!CanTest || equipment == null)
            return;

        bool result = equipmentManager.TryEquip(equipment);

        Debug.Log($"Equip {equipment.name}: {result}");
    }

    #endregion

    #region Durability Testing

    [ContextMenu("Durability/Reduce A")]
    public void ReduceDurabilityA()
    {
        ReduceDurability(equipmentA);
    }

    [ContextMenu("Durability/Reduce B")]
    public void ReduceDurabilityB()
    {
        ReduceDurability(equipmentB);
    }

    [ContextMenu("Durability/Break A")]
    public void BreakA()
    {
        BreakEquipment(equipmentA);
    }

    [ContextMenu("Durability/Break B")]
    public void BreakB()
    {
        BreakEquipment(equipmentB);
    }

    [ContextMenu("Durability/Repair A")]
    public void RepairA()
    {
        RepairEquipment(equipmentA);
    }

    [ContextMenu("Durability/Repair B")]
    public void RepairB()
    {
        RepairEquipment(equipmentB);
    }

    private void ReduceDurability(
        EquipmentInstance equipment)
    {
        if (!CanTest || equipment == null)
            return;

        equipment.Durability.Degrade(durabilityReduction);

        InspectEquipment(equipment);
    }

    private void BreakEquipment(
        EquipmentInstance equipment)
    {
        if (!CanTest || equipment == null)
            return;

        equipment.Durability.Degrade(
            equipment.Durability.CurrentDurability);

        InspectEquipment(equipment);
    }

    private void RepairEquipment(
        EquipmentInstance equipment)
    {
        if (!CanTest || equipment == null)
            return;

        equipment.Durability.Repair(
            equipment.Durability.MaxDurability);

        InspectEquipment(equipment);
    }

    #endregion

    #region Power Testing

    [ContextMenu("Power/Deplete Power")]
    public void DepletePower()
    {
        if (!CanTest || Power == null)
            return;

        Power.TryConsume(Power.CurrentPower);

        InspectPower();
        InspectEquippedEquipment();
    }

    [ContextMenu("Power/Restore Power")]
    public void RestorePower()
    {
        if (!CanTest || Power == null)
            return;

        Power.Restore(Power.MaxPower);

        InspectPower();
        InspectEquippedEquipment();
    }

    [ContextMenu("Power/Inspect Power")]
    public void InspectPower()
    {
        if (!CanTest || Power == null)
            return;

        Debug.Log(
            $"Power: {Power.CurrentPower}/{Power.MaxPower}\n" +
            $"Has Power: {Power.HasPower}\n" +
            $"Depleted: {Power.IsDepleted}");
    }

    #endregion

    #region State Inspection

    [ContextMenu("Validation/Inspect Equipment A")]
    public void InspectA()
    {
        InspectEquipment(equipmentA);
    }

    [ContextMenu("Validation/Inspect Equipment B")]
    public void InspectB()
    {
        InspectEquipment(equipmentB);
    }

    [ContextMenu("Validation/Inspect Equipped Equipment")]
    public void InspectEquippedEquipment()
    {
        if (!CanTest)
            return;

        EquipmentInstance equipment =
            equipmentManager.GetEquipment(
                EquipmentSlotType.RightArm);

        if (equipment == null)
        {
            Debug.Log("Right arm slot is empty.");
            return;
        }

        InspectEquipment(equipment);
    }

    [ContextMenu("Validation/Inspect Right Arm Slot")]
    public void InspectSlot()
    {
        if (!CanTest)
            return;

        EquipmentSlot slot = equipmentManager.GetSlot(
            EquipmentSlotType.RightArm);

        if (slot == null)
        {
            Debug.LogWarning("Right arm slot not found.");
            return;
        }

        Debug.Log(
            $"Slot: {slot.SlotType}\n" +
            $"Occupied: {slot.IsOccupied}\n" +
            $"Equipment: {slot.CurrentEquipment}");
    }

    private void InspectEquipment(
        EquipmentInstance equipment)
    {
        if (!CanTest || equipment == null)
            return;

        Debug.Log(
            $"Equipment: {equipment.name}\n" +
            $"Instance ID: {equipment.InstanceID}\n" +
            $"Owner: {equipment.Owner}\n" +
            $"Equipped: {equipment.IsEquipped}\n" +
            $"Operational: {equipment.IsOperational}\n" +
            $"Functional: {equipment.Durability.IsFunctional}\n" +
            $"Durability: " +
            $"{equipment.Durability.CurrentDurability}/" +
            $"{equipment.Durability.MaxDurability}\n" +
            $"Requires Power: {equipment.Data.RequiresPower}\n" +
            $"Parent: {equipment.transform.parent}",
            equipment);
    }

    #endregion

    #region Event Testing

    [ContextMenu("Events/Reset Event Counter")]
    public void ResetEventCounter()
    {
        equipmentChangeCount = 0;

        Debug.Log("Equipment event counter reset.");
    }

    [ContextMenu("Events/Inspect Event Counter")]
    public void InspectEventCounter()
    {
        Debug.Log(
            $"Equipment change events: {equipmentChangeCount}");
    }

    private void HandleEquipmentChanged(
        EquipmentSlotType slotType,
        EquipmentInstance previousEquipment,
        EquipmentInstance currentEquipment)
    {
        equipmentChangeCount++;

        Debug.Log(
            $"Equipment Event #{equipmentChangeCount}\n" +
            $"Slot: {slotType}\n" +
            $"Previous: {previousEquipment}\n" +
            $"Current: {currentEquipment}");
    }

    #endregion
}