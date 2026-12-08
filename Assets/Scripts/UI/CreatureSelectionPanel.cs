using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class CreatureSelectionPanel : MonoBehaviour
{
    [Header("References")]
    public GameObject panelRoot;
    public Transform gridParent;
    public GameObject slotButtonPrefab;

    [Header("Settings")]
    public string creatorSceneName = "PokeCreator";

    private void Start()
    {
        panelRoot.SetActive(false);
    }

    // Hook this to the "open" button.
    public void Open()
    {
        panelRoot.SetActive(true);
        Refresh();
    }

    // Hook this to a close button.
    public void Close()
    {
        panelRoot.SetActive(false);
    }

    private void Refresh()
    {
        // Remove old slots.
        for (int i = gridParent.childCount - 1; i >= 0; i--)
        {
            Transform child = gridParent.GetChild(i);
            child.SetParent(null);
            Destroy(child.gameObject);
        }

        // Create one button per slot.
        for (int i = 0; i < CreatureSession.MaxSlots; i++)
        {
            int slotIndex = i;
            CreatureData data = CreatureSession.Creatures[i];

            GameObject slotObject = Instantiate(slotButtonPrefab, gridParent);

            TMP_Text label = slotObject.GetComponentInChildren<TMP_Text>();
            Button button = slotObject.GetComponent<Button>();

            if (data != null)
            {
                label.text = data.creatureName;
                button.interactable = true;
                button.onClick.AddListener(() => SelectCreature(slotIndex));

                CreaturePreviewView preview =
                    slotObject.GetComponentInChildren<CreaturePreviewView>();

                if (preview != null)
                {
                    preview.Show(data);
                }
            }
            else
            {
                label.text = "Empty";
                button.interactable = false;
            }
        }
    }

    private void SelectCreature(int slotIndex)
    {
        CreatureSession.SelectedIndex = slotIndex;
        SceneManager.LoadScene(creatorSceneName);
    }
}