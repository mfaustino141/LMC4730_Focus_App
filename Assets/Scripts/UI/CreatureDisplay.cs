using UnityEngine;

[RequireComponent(typeof(CreaturePreviewView))]
public class CreatureDisplay : MonoBehaviour
{
    [Tooltip("Which creature slot this spot shows (0 = first).")]
    public int slotIndex = 0;

    private void Start()
    {
        CreaturePreviewView preview = GetComponent<CreaturePreviewView>();

        CreatureData data = null;

        if (slotIndex >= 0 && slotIndex < CreatureSession.Creatures.Length)
        {
            data = CreatureSession.Creatures[slotIndex];
        }

        if (data != null)
        {
            preview.Show(data);
        }
        else
        {
            // No creature in this slot, so hide the spot.
            gameObject.SetActive(false);
        }
    }
}