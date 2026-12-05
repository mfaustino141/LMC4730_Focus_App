using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CreatureInteraction : MonoBehaviour
{
    [Header("References")]
    public Camera mainCamera;
    public Transform creatureRoot;

    public CreatureWander wander;
    public CreatureAnimation animationController;

    public Slider bondMeter;

    [Header("Petting Settings")]
    public float happinessIncrease = 0.004f;
    public float bondIncrease = 0.0008f;
    public float bondDecay = 0.01f;

    private float happiness;
    private float bond;

    private bool isPetting;

    private void Update()
    {
        Pointer pointer = Pointer.current;

        if (pointer == null)
            return;

        Vector2 screenPosition =
            pointer.position.ReadValue();

        bool pointerPressed =
            pointer.press.isPressed;

        bool touchingCreature =
            IsTouchingCreature(screenPosition);

        // Only pet when the pointer is pressed
        // and positioned over the creature.
        isPetting = pointerPressed && touchingCreature;

        if (isPetting)
        {
            Vector2 movement =
                pointer.delta.ReadValue();

            float movementAmount = movement.magnitude;

            if (movementAmount > 0)
            {
                happiness = Mathf.Clamp01(
                    happiness +
                    movementAmount * happinessIncrease
                );

                bond = Mathf.Clamp01(
                    bond +
                    movementAmount * bondIncrease
                );
            }
        }

        // Happiness decreases when the creature
        // is no longer being petted.
        happiness = Mathf.MoveTowards(
            happiness,
            0f,
            Time.deltaTime * (isPetting ? 0.05f : 0.25f)
        );

        // Bond decreases much more slowly.
        bond = Mathf.MoveTowards(
            bond,
            0f,
            Time.deltaTime * bondDecay
        );

        // Update the movement system.
        if (wander != null)
        {
            wander.SetPetting(isPetting);
        }

        // Update the animation system.
        if (animationController != null)
        {
            animationController.SetHappy(happiness);
        }

        // Update the bonding meter.
        if (bondMeter != null)
        {
            bondMeter.value = bond;
        }
    }

    private bool IsTouchingCreature(Vector2 screenPosition)
    {
        Ray ray = mainCamera.ScreenPointToRay(
            screenPosition
        );

        RaycastHit[] hits = Physics.RaycastAll(ray);

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform == creatureRoot ||
                hit.transform.IsChildOf(creatureRoot))
            {
                return true;
            }
        }

        return false;
    }
}
