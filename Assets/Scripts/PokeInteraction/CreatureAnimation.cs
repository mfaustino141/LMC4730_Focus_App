
using UnityEngine;

public class CreatureAnimation : MonoBehaviour
{
    [Header("References")]
    public CreatureWander wander;
    public Transform visualRoot;

    public Transform head;
    public Transform leftArm;
    public Transform rightArm;
    public Transform leftLeg;
    public Transform rightLeg;
    public Transform tail;

    [Header("Animation Settings")]
    public float legSwingAmount = 35f;
    public float legSwingSpeed = 7f;
    public float bobAmount = 0.07f;

    private float animationPhase;
    private float baseY;

    private float happy;

    private void Start()
    {
        if (visualRoot != null)
        {
            baseY = visualRoot.localPosition.y;
        }
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        float time = Time.time;

        float walkSpeed = wander != null
            ? wander.WalkSpeed
            : 0f;

        // Advance the walking animation.
        animationPhase += dt * legSwingSpeed * walkSpeed;

        float swing =
            Mathf.Sin(animationPhase) *
            legSwingAmount * walkSpeed;

        // Animate legs in opposite directions.
        if (leftLeg != null)
        {
            leftLeg.localRotation =
                Quaternion.Euler(swing, 0f, 0f);
        }

        if (rightLeg != null)
        {
            rightLeg.localRotation =
                Quaternion.Euler(-swing, 0f, 0f);
        }

        // Animate arms in opposite directions.
        if (leftArm != null)
        {
            leftArm.localRotation =
                Quaternion.Euler(-swing, 0f, 0f);
        }

        if (rightArm != null) {
            rightArm.localRotation =
                Quaternion.Euler(swing, 0f, 0f);
        }

        // Make the creature bob while walking.
        if (visualRoot != null)
        {
            float bob =
                Mathf.Abs(Mathf.Sin(animationPhase)) *
                bobAmount * walkSpeed;

            visualRoot.localPosition = new Vector3(
                visualRoot.localPosition.x,
                baseY + bob,
                visualRoot.localPosition.z
            );

            // Small happy squash effect.
            float squash = Mathf.Sin(time * 16f) *
                           0.04f * happy;

            visualRoot.localScale = new Vector3(
                1f - squash,
                1f + squash,
                1f - squash
            );
        }

        // Make the tail sway.
        if (tail != null)
        {
            float tailMovement =
                Mathf.Sin(time * 3f) * 15f;

            tail.localRotation =
                Quaternion.Euler(0f, tailMovement, 0f);
        }

        // Make the head gently move.
        if (head != null)
        {
            float headMovement =
                Mathf.Sin(time * 2f) * 3f;

            head.localRotation =
                Quaternion.Euler(headMovement, 0f, 0f);
        }

        // Happiness gradually fades.
        happy = Mathf.MoveTowards(
            happy,
            0f,
            dt * 0.2f
        );
    }

    public void SetHappy(float value)
    {
        happy = Mathf.Clamp01(value);
    }
}
