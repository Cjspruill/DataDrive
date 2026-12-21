using UnityEngine;

public class EquipmentSlot : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private EquipmentSlotType slotType;
    [SerializeField] private Transform attachmentPoint;

    public EquipmentSlotType SlotType => slotType;

    public Transform AttachmentPoint => attachmentPoint;

    public EquipmentInstance CurrentEquipment
    {
        get;
        private set;
    }

    public bool IsOccupied => CurrentEquipment != null;

    private void Awake()
    {
        if (attachmentPoint == null)
            attachmentPoint = transform;
    }

    public bool IsCompatible(EquipmentInstance equipment)
    {
        return equipment != null &&
               equipment.Data != null &&
               equipment.Data.SlotType == slotType;
    }

    public bool CanAttach(EquipmentInstance equipment)
    {
        return !IsOccupied &&
               IsCompatible(equipment) &&
               !equipment.IsEquipped;
    }

    internal bool Attach(EquipmentInstance equipment)
    {
        if (!CanAttach(equipment))
            return false;

        CurrentEquipment = equipment;

        equipment.transform.SetParent(attachmentPoint, false);
        equipment.transform.localPosition = Vector3.zero;
        equipment.transform.localRotation = Quaternion.identity;

        return true;
    }

    internal EquipmentInstance Detach()
    {
        if (!IsOccupied)
            return null;

        EquipmentInstance equipment = CurrentEquipment;

        CurrentEquipment = null;

        equipment.transform.SetParent(null, true);

        return equipment;
    }
}