using UnityEngine;

[System.Serializable]
public class CreaturePartSlot
{
    public string partName;

    public Transform attachmentPoint;

    public GameObject[] options;public GameObject defaultSphere;

    [HideInInspector]
    public int currentIndex = 0;

    [HideInInspector]
    public GameObject currentInstance;
}

public class CreatureCustomizer : MonoBehaviour
{
    public bool isInitializing = true;
    public CreaturePartSlot[] partSlots;
    public CreatureCustomizer2D preview2D;
    public GameObject defaultShape;


    private void ApplyEditedState()
    {
        // No shape assigned: leave the parts alone.
        if (defaultShape == null)
            return;

        bool edited = CreatureSession.CurrentCreature != null &&
                      CreatureSession.CurrentCreature.hasBeenEdited;

        defaultShape.SetActive(!edited);

        // Hide or show the attachment points (and the parts under them).
        foreach (CreaturePartSlot slot in partSlots)
        {
            if (slot.attachmentPoint != null)
                slot.attachmentPoint.gameObject.SetActive(edited);
        }
    }

    public void Start()
    {
        isInitializing = true;

        int[] savedIndices = null;

        if (CreatureSession.CurrentCreature != null &&
            CreatureSession.CurrentCreature.partIndices != null)
        {
            savedIndices =
                (int[])CreatureSession.CurrentCreature.partIndices.Clone();
        }

        for (int i = 0; i < partSlots.Length; i++)
        {
            int savedIndex = 0;

            if (savedIndices != null && i < savedIndices.Length)
            {
                savedIndex = savedIndices[i];
            }

            SelectPart(i, savedIndex);
        }

        ApplyEditedState();

        isInitializing = false;
    }

    public void ChangePart(int slotIndex, int direction)
    {
        CreaturePartSlot slot = partSlots[slotIndex];

        if (slot.options == null || slot.options.Length == 0)
            return;

        // Calculate the next option.
        slot.currentIndex += direction;

        // Wrap around if we reach either end.
        if (slot.currentIndex >= slot.options.Length)
            slot.currentIndex = 0;

        if (slot.currentIndex < 0)
            slot.currentIndex = slot.options.Length - 1;

        // Remove the previous body part.
        if (slot.currentInstance != null)
        {
            Destroy(slot.currentInstance);
        }

        // Create the newly selected body part.
        GameObject selectedPart = slot.options[slot.currentIndex];

        slot.currentInstance = Instantiate(
            selectedPart,
            slot.attachmentPoint
        );

        // Align the prefab with its attachment point.
        slot.currentInstance.transform.localPosition = Vector3.zero;
        //slot.currentInstance.transform.localRotation = Quaternion.identity;
        //slot.currentInstance.transform.localScale = Vector3.one;
    }
    public void SelectPart(int slotIndex, int optionIndex)
    {
        //Debug.Log(
        //    "SelectPart called by: " + gameObject.name +
        //    " | Category: " + slotIndex +
        //    " | Option received: " + optionIndex
        //);
        CreaturePartSlot slot = partSlots[slotIndex];

        if (slot.options == null || slot.options.Length == 0)
            return;

        // Keep the selected index within the available options.
        optionIndex = Mathf.Clamp(
            optionIndex,
            0,
            slot.options.Length - 1
        );

        // Update the selected index.
        slot.currentIndex = optionIndex;

        //Debug.Log(
        //    "Selected category: " + slotIndex +
        //    " | Option: " + optionIndex +
        //    " | Stored index: " + partSlots[slotIndex].currentIndex
        //);

        // Remove the previous body part.
        if (slot.currentInstance != null)
        {
            Destroy(slot.currentInstance);
        }

        // Instantiate the selected body part.
        GameObject selectedPart = slot.options[optionIndex];

        slot.currentInstance = Instantiate(
            selectedPart,
            slot.attachmentPoint
        );

        // Reset its local transform.
        slot.currentInstance.transform.localPosition = Vector3.zero;
        //slot.currentInstance.transform.localRotation = Quaternion.identity;

        //SaveCurrentConfiguration();
        if (!isInitializing)
        {
            SaveCurrentConfiguration();
            CreatureSession.CurrentCreature.hasBeenEdited = true;
            ApplyEditedState();

            if (preview2D != null)
            {
                preview2D.Refresh();
            }
        }
    }
    public void SaveCurrentConfiguration()
    {
        // Create the data object if one doesn't exist.
        if (CreatureSession.CurrentCreature == null)
        {
            CreatureSession.CurrentCreature = new CreatureData();
        }

        CreatureData data = CreatureSession.CurrentCreature;

        // Make sure the array has the correct size.
        if (data.partIndices == null ||
            data.partIndices.Length != partSlots.Length)
        {
            data.partIndices = new int[partSlots.Length];
        }

        // Store each selected body part.
        for (int i = 0; i < partSlots.Length; i++)
        {
            data.partIndices[i] = partSlots[i].currentIndex;
        }

        //Debug.Log("----- SAVED CREATURE CONFIGURATION -----");

        //for (int i = 0; i < CreatureSession.CurrentCreature.partIndices.Length; i++)
        //{
        //    Debug.Log(
        //        "Saved slot " + i + ": " +
        //        CreatureSession.CurrentCreature.partIndices[i]
        //    );
        //}
    }
}