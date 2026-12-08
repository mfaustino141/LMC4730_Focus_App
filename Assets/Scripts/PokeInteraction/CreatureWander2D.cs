using UnityEngine;

public class CreatureWander2D : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 80f;           // pixels/sec for UI (use ~1 for world space)
    public Vector2 wanderArea = new Vector2(400f, 200f); // fallback if no bounds are set
    public float stoppingDistance = 5f;

    [Header("Timing")]
    public float minIdleTime = 1.5f;
    public float maxIdleTime = 4f;

    private RectTransform rect;
    private Vector2 startPosition;
    private Vector2 target;
    private bool isWalking;
    private bool isBeingPetted;
    private float idleTimer;

    // Screen bounds handed over by the habitat.
    private bool hasBounds;
    private Rect bounds;

    public float WalkSpeed { get; private set; }

    private void Start()
    {
        rect = transform as RectTransform;
        startPosition = Position;
        idleTimer = Random.Range(minIdleTime, maxIdleTime);
    }

    // Called by the habitat right after the creature is spawned.
    public void SetBounds(Rect area)
    {
        bounds = area;
        hasBounds = true;
    }

    private Vector2 Position
    {
        get => rect != null ? rect.anchoredPosition : (Vector2)transform.localPosition;
        set
        {
            if (rect != null) rect.anchoredPosition = value;
            else transform.localPosition = new Vector3(value.x, value.y, transform.localPosition.z);
        }
    }

    private void Update()
    {
        if (isBeingPetted)
        {
            WalkSpeed = 0f;
            return;
        }

        if (isWalking)
        {
            Vector2 pos = Position;
            Vector2 direction = target - pos;

            if (direction.magnitude <= stoppingDistance)
            {
                isWalking = false;
                idleTimer = Random.Range(minIdleTime, maxIdleTime);
                WalkSpeed = 0f;
                return;
            }

            // Face the direction of travel by flipping X.
            if (Mathf.Abs(direction.x) > 0.01f)
            {
                Vector3 scale = transform.localScale;
                scale.x = Mathf.Abs(scale.x) * Mathf.Sign(direction.x);
                transform.localScale = scale;
            }

            Vector2 newPos = pos + direction.normalized * moveSpeed * Time.deltaTime;

            // Never leave the allowed area.
            if (hasBounds)
            {
                newPos.x = Mathf.Clamp(newPos.x, bounds.xMin, bounds.xMax);
                newPos.y = Mathf.Clamp(newPos.y, bounds.yMin, bounds.yMax);
            }

            Position = newPos;
            WalkSpeed = 1f;
        }
        else
        {
            WalkSpeed = 0f;
            idleTimer -= Time.deltaTime;

            if (idleTimer <= 0f)
            {
                if (hasBounds)
                {
                    // Pick a destination anywhere inside the screen bounds.
                    target = new Vector2(
                        Random.Range(bounds.xMin, bounds.xMax),
                        Random.Range(bounds.yMin, bounds.yMax));
                }
                else
                {
                    target = startPosition + new Vector2(
                        Random.Range(-wanderArea.x, wanderArea.x),
                        Random.Range(-wanderArea.y, wanderArea.y));
                }

                isWalking = true;
            }
        }
    }

    public void SetPetting(bool value)
    {
        isBeingPetted = value;
    }
}