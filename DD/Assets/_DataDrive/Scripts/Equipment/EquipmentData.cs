using UnityEngine;

public enum EquipmentSlotType
{
    Head,
    Torso,
    LeftArm,
    RightArm,
    Legs,
    Back
}

[CreateAssetMenu(
    fileName = "NewEquipmentData",
    menuName = "Data Drive/Equipment/Equipment Data")]
public class EquipmentData : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string equipmentName;

    [TextArea]
    [SerializeField] private string description;

    [SerializeField] private Sprite icon;

    [Header("Equipment")]
    [SerializeField] private EquipmentSlotType slotType;
    [SerializeField] private GameObject equipmentPrefab;

    [Header("Durability")]
    [Min(1f)]
    [SerializeField] private float maxDurability = 100f;

    [Header("Power")]
    [SerializeField] private bool requiresPower;

    public string EquipmentName => equipmentName;
    public string Description => description;
    public Sprite Icon => icon;

    public EquipmentSlotType SlotType => slotType;
    public GameObject EquipmentPrefab => equipmentPrefab;

    public float MaxDurability => maxDurability;
    public bool RequiresPower => requiresPower;
}