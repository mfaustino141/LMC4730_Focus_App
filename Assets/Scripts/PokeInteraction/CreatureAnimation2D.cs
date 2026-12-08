using UnityEngine;

public class CreatureAnimation2D : MonoBehaviour
{
    [Header("References")]
    public CreatureWander2D wander;
    public Transform visualRoot;

    // Assign the anchor objects (the slots), not the spawned parts.
    public Transform head;
    public Transform leftArm;
    public Transform rightArm;
    public Transform leftLeg;
    public Transform rightLeg;
    public Transform tail;

    [Header("Animation Settings")]
    public float legSwingAmount = 25f;
    public float legSwingSpeed = 7f;
    public float bobAmount = 8f;      // in UI pixels (use ~0.1 for world space)
    public float tailWagAmount = 15f;
    public float headBobAmount = 3f;

    private float animationPhase;
    private float happy;

    // Remember the rest pose so animation is applied on top of it.
    private Vector3 visualRootBasePos;
    private float headBaseRot, leftArmBaseRot, rightArmBaseRot;
    private float leftLegBaseRot, rightLegBaseRot, tailBaseRot;

    private void Start()
    {
        if (visualRoot != null) visualRootBasePos = visualRoot.localPosition;

        headBaseRot = GetZ(head);
        leftArmBaseRot = GetZ(leftArm);
        rightArmBaseRot = GetZ(rightArm);
        leftLegBaseRot = GetZ(leftLeg);
        rightLegBaseRot = GetZ(rightLeg);
        tailBaseRot = GetZ(tail);
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        float time = Time.time;

        float walkSpeed = wander != null ? wander.WalkSpeed : 0f;

        animationPhase += dt * legSwingSpeed * walkSpeed;

        float swing = Mathf.Sin(animationPhase) * legSwingAmount * walkSpeed;

        // Legs and arms swing in opposite directions.
        SetZ(leftLeg, leftLegBaseRot + swing);
        SetZ(rightLeg, rightLegBaseRot - swing);
        SetZ(leftArm, leftArmBaseRot - swing);
        SetZ(rightArm, rightArmBaseRot + swing);

        // Walking bob and happy squash.
        if (visualRoot != null)
        {
            float bob = Mathf.Abs(Mathf.Sin(animationPhase)) * bobAmount * walkSpeed;

            visualRoot.localPosition = visualRootBasePos + new Vector3(0f, bob, 0f);

            float squash = Mathf.Sin(time * 16f) * 0.04f * happy;

            visualRoot.localScale = new Vector3(1f + squash, 1f - squash, 1f);
        }

        // Tail wag.
        SetZ(tail, tailBaseRot + Mathf.Sin(time * 3f) * tailWagAmount);

        // Gentle head bob.
        SetZ(head, headBaseRot + Mathf.Sin(time * 2f) * headBobAmount);

        // Happiness gradually fades.
        happy = Mathf.MoveTowards(happy, 0f, dt * 0.2f);
    }

    public void SetHappy(float value)
    {
        happy = Mathf.Clamp01(value);
    }

    private static float GetZ(Transform t)
    {
        return t != null ? t.localEulerAngles.z : 0f;
    }

    private static void SetZ(Transform t, float z)
    {
        if (t != null) t.localRotation = Quaternion.Euler(0f, 0f, z);
    }
}