using UnityEngine;

public class CreatureWander : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 1.1f;
    public float rotationSpeed = 6f;
    public float wanderRadius = 4f;
    public float stoppingDistance = 0.15f;

    [Header("Timing")]
    public float minIdleTime = 1.5f;
    public float maxIdleTime = 4f;

    private Vector3 targetPosition;
    private bool isWalking;
    private bool isBeingPetted;

    private float idleTimer;

    public float WalkSpeed
    {
        get;
        private set;
    }

    private void Start()
    {
        PickNewDestination();
        isWalking = false;
        idleTimer = Random.Range(minIdleTime, maxIdleTime);
    }

    private void Update()
    {
        // Don't wander while being petted.
        if (isBeingPetted)
        {
            WalkSpeed = 0f;
            return;
        }

        if (isWalking)
        {
            WalkTowardsDestination();
        }
        else
        {
            WalkSpeed = 0f;
            idleTimer -= Time.deltaTime;

            if (idleTimer <= 0)
            {
                PickNewDestination();
            }
        }
    }

    private void PickNewDestination()
    {
        Vector2 randomPoint =
            Random.insideUnitCircle * wanderRadius;

        targetPosition = new Vector3(
            randomPoint.x,
            transform.position.y,
            randomPoint.y
        );

        isWalking = true;
    }

    private void WalkTowardsDestination()
    {
        Vector3 direction =
            targetPosition - transform.position;

        direction.y = 0f;

        if (direction.magnitude <= stoppingDistance)
        {
            isWalking = false;

            idleTimer = Random.Range(
                minIdleTime,
                maxIdleTime
            );

            WalkSpeed = 0f;
            return;
        }

        // Rotate toward the destination.
        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );

        // Move forward.
        transform.position +=
            transform.forward * moveSpeed * Time.deltaTime;

        WalkSpeed = 1f;
    }

    public void SetPetting(bool value)
    {
        isBeingPetted = value;
    }
}
