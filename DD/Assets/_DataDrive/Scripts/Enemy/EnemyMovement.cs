using UnityEngine;
using UnityEngine.AI;

[DisallowMultipleComponent]
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMovement : MonoBehaviour
{
    private NavMeshAgent agent;

    public bool CanNavigate =>
        agent != null &&
        agent.isActiveAndEnabled &&
        agent.isOnNavMesh;

    public Vector3 Velocity =>
        CanNavigate ? agent.velocity : Vector3.zero;

    public float CurrentSpeed => Velocity.magnitude;

    public bool IsMoving => CurrentSpeed > 0.1f;

    public bool HasReachedDestination =>
        CanNavigate &&
        !agent.pathPending &&
        agent.hasPath &&
        agent.remainingDistance <= agent.stoppingDistance;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void Initialize(EnemyData data)
    {
        agent.speed = data.movementSpeed;
        agent.acceleration = data.acceleration;
        agent.angularSpeed = data.rotationSpeed;
        agent.stoppingDistance = data.attackRange;

        agent.autoBraking = true;
        agent.updateRotation = true;
    }

    public bool MoveTo(Vector3 destination)
    {
        if (!CanNavigate)
            return false;

        agent.isStopped = false;

        return agent.SetDestination(destination);
    }

    public void Stop()
    {
        if (!CanNavigate)
            return;

        agent.isStopped = true;
        agent.ResetPath();
    }

    public void FaceTarget(Vector3 targetPosition)
    {
        Vector3 direction =
            targetPosition - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            agent.angularSpeed * Time.deltaTime);
    }
}