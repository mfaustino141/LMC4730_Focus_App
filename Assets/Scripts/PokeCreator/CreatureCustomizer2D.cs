using UnityEngine;

[System.Serializable]
public class CreaturePartSlot2D
{
    public string partName;

    // Where this part attaches (a RectTransform for UI, any Transform for sprites).
    public Transform attachmentPoint;

    // Same order as the 3D options for this slot.
    public GameObject[] options;

    [HideInInspector]
    public GameObject currentInstance;
}

public class CreatureCustomizer2D : MonoBehaviour
{
    // Must be in the same order as CreatureCustomizer.partSlots.
    public CreaturePartSlot2D[] partSlots;

    // Shown instead of the parts until the creature has been edited.
    public GameObject defaultImage;

    public bool buildFromSessionOnStart = true;

    private void Start()
    {
        if (buildFromSessionOnStart)
        {
            Refresh();
        }
    }

    public void Refresh()
    {
        Build(CreatureSession.CurrentCreature);
    }
    // Rebuilds every part from the current session data.
    public void Build(CreatureData data)
    {
        bool edited = data != null && data.hasBeenEdited;

        if (defaultImage != null)
            defaultImage.SetActive(!edited);

        // Hide or show the anchors (and the parts under them).
        foreach (CreaturePartSlot2D slot in partSlots)
        {
            if (slot.attachmentPoint != null)
                slot.attachmentPoint.gameObject.SetActive(edited);
        }

        if (!edited)
            return;

        int[] indices = data.partIndices;

        for (int i = 0; i < partSlots.Length; i++)
        {
            int index = 0;

            if (indices != null && i < indices.Length)
                index = indices[i];

            BuildSlot(partSlots[i], index);
        }
    }

    private void BuildSlot(CreaturePartSlot2D slot, int optionIndex)
    {
        // Remove the previous part.
        if (slot.currentInstance != null)
        {
            Destroy(slot.currentInstance);
            slot.currentInstance = null;
        }

        if (slot.options == null || slot.options.Length == 0)
            return;

        optionIndex = Mathf.Clamp(optionIndex, 0, slot.options.Length - 1);

        slot.currentInstance = Instantiate(
            slot.options[optionIndex],
            slot.attachmentPoint
        );

        // Align with the attachment point.
        Transform t = slot.currentInstance.transform;
        RectTransform rect = t as RectTransform;

        if (rect != null)
            rect.anchoredPosition = Vector2.zero;
        else
            t.localPosition = Vector3.zero;

        //t.localRotation = Quaternion.identity;
        t.localScale = Vector3.one;
    }
}