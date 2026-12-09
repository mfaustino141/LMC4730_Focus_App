
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CreatureCustomizationUI : MonoBehaviour
{
    [Header("References")]
    public CreatureCustomizer creatureCustomizer;

    public Transform optionsGrid;

    public GameObject optionButtonPrefab;

    [Header("Category Names")]
    public string[] categoryNames =
    {
        "Head",
        "Torso",
        "Left Arm",
        "Right Arm",
        "Left Leg",
        "Right Leg",
        "Tail"
    };

    private int selectedCategory = -1;

    // Called when a category button is clicked.
    public void ShowCategory(int categoryIndex)
    {
        selectedCategory = categoryIndex;

        // Remove the previous option buttons.
        foreach (Transform child in optionsGrid)
        {
            Destroy(child.gameObject);
        }

        // Get the selected body part.
        CreaturePartSlot slot =
            creatureCustomizer.partSlots[categoryIndex];

        // Create a button for every available option.
        for (int i = 0; i < slot.options.Length; i++)
        {
            // Don't show options the player hasn't unlocked yet.
            if (!creatureCustomizer.IsOptionUnlocked(categoryIndex, i))
                continue;

            int optionIndex = i;

            GameObject buttonObject = Instantiate(
                optionButtonPrefab,
                optionsGrid
            );

            TMP_Text buttonText =
                buttonObject.GetComponentInChildren<TMP_Text>();

            if (buttonText != null)
            {
                buttonText.text = slot.options[i].name;
            }

            Button button =
                buttonObject.GetComponent<Button>();

            // Highlight the currently selected option.
            Image buttonImage =
                buttonObject.GetComponent<Image>();

            if (buttonImage != null)
            {
                buttonImage.color =
                    (i == slot.currentIndex)
                    ? new Color(0.4f, 0.8f, 0.5f)
                    : Color.white;
            }

            button.onClick.AddListener(() =>
            {
                SelectOption(optionIndex);
            });
        }
    }

    // Called when an option button is clicked.
    public void SelectOption(int optionIndex)
    {
        //Debug.Log(
        //    "Button clicked | Category: " + selectedCategory +
        //    " | Option index: " + optionIndex
        //);
        creatureCustomizer.SelectPart(
            selectedCategory,
            optionIndex
        );

        // Refresh the panel to update the highlight.
        ShowCategory(selectedCategory);
    }

    // Rebuilds the open category so the highlight matches the current selection.
    public void RefreshCurrentCategory()
    {
        if (selectedCategory >= 0)
        {
            ShowCategory(selectedCategory);
        }
    }
}
