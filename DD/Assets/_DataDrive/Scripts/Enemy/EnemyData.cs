using UnityEngine;

[CreateAssetMenu(
    fileName = "NewEnemyData",
    menuName = "Data Drive/Enemies/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Identity")]
    public string enemyName = "Prototype Enemy";

    [Header("Resources")]
    [Min(1f)]
    public float maxHealth = 100f;

    [Min(1f)]
    public float maxStamina = 100f;

    [Min(0f)]
    public float maxPower = 100f;

    [Header("Movement")]
    [Min(0f)]
    public float movementSpeed = 3.5f;

    [Min(0f)]
    public float acceleration = 8f;

    [Min(0f)]
    public float rotationSpeed = 360f;

    [Header("Detection")]
    [Min(0f)]
    public float detectionRange = 15f;

    [Min(0f)]
    public float disengageRange = 20f;

    [Header("Combat")]
    [Min(0f)]
    public float attackRange = 2f;

    [Min(0f)]
    public float attackCooldown = 1.5f;

    private void OnValidate()
    {
        disengageRange = Mathf.Max(
            detectionRange,
            disengageRange);
    }
}