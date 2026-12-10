using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CreatureCustomizationUI : MonoBehaviour
{
    [Header("References")]
    public CreatureCustomizer creatureCustomizer;
    public CreatureCustomizer2D creatureCustomizer2D; // Source of the 2D previews
    public Transform optionsGrid;
    public GameObject optionButtonPrefab;

    [Header("Category Names")]
    public string[] categoryNames =
    {
        "Head", "Torso", "Left Arm", "Right Arm",
        "Left Leg", "Right Leg", "Tail"
    };

    private int selectedCategory = -1;
    private System.Collections.IEnumerator Start()
    {
        // Wait one frame so the creature and UI layout finish setting up.
        yield return null;

        // Don't override a category the player has already picked.
        if (selectedCategory < 0)
        {
            ShowCategory(0); // 0 = Head
        }
    }

    // Called when a category button is clicked.
    public void ShowCategory(int categoryIndex)
    {
        selectedCategory = categoryIndex;

        // Remove the previous option buttons.
        foreach (Transform child in optionsGrid)
        {
            Destroy(child.gameObject);
        }

        CreaturePartSlot slot = creatureCustomizer.partSlots[categoryIndex];

        for (int i = 0; i < slot.options.Length; i++)
        {
            // Don't show options the player hasn't unlocked yet.
            if (!creatureCustomizer.IsOptionUnlocked(categoryIndex, i))
                continue;

            int optionIndex = i;

            GameObject buttonObject = Instantiate(optionButtonPrefab, optionsGrid);

            SetPreview(buttonObject, categoryIndex, i, slot.options[i].name);

            // Highlight the currently selected option.
            Image buttonImage = buttonObject.GetComponent<Image>();

            if (buttonImage != null)
            {
                buttonImage.color = (i == slot.currentIndex)
                    ? new Color(0.4f, 0.8f, 0.5f)
                    : Color.white;
            }

            Button button = buttonObject.GetComponent<Button>();
            button.onClick.AddListener(() => SelectOption(optionIndex));
        }
    }

    // Puts a copy of the full 2D part on the button.
    private void SetPreview(GameObject buttonObject, int categoryIndex,
                            int optionIndex, string fallbackName)
    {
        TMP_Text buttonText = buttonObject.GetComponentInChildren<TMP_Text>();
        GameObject prefab = Get2DPrefab(categoryIndex, optionIndex);

        if (prefab == null)
        {
            if (buttonText != null)
                buttonText.text = fallbackName;
            return;
        }

        if (buttonText != null)
            buttonText.text = "";

        GameObject preview = Instantiate(prefab, buttonObject.transform);
        preview.transform.localPosition = Vector3.zero;
        preview.transform.localScale = Vector3.one;

        // Let clicks pass through to the button.
        foreach (Graphic graphic in preview.GetComponentsInChildren<Graphic>())
        {
            graphic.raycastTarget = false;
        }

        FitInside(preview, (RectTransform)buttonObject.transform);
    }

    // Scales and centers the preview so the whole part fits on the button.
    private void FitInside(GameObject preview, RectTransform buttonRect)
    {
        // Make sure the grid has sized the button first.
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)optionsGrid);

        Graphic[] graphics = preview.GetComponentsInChildren<Graphic>();
        if (graphics.Length == 0)
            return;

        // Find the area covered by all of the part's images.
        Vector3 min = Vector3.positiveInfinity;
        Vector3 max = Vector3.negativeInfinity;
        Vector3[] corners = new Vector3[4];

        foreach (Graphic graphic in graphics)
        {
            graphic.rectTransform.GetWorldCorners(corners);

            foreach (Vector3 corner in corners)
            {
                Vector3 point = buttonRect.InverseTransformPoint(corner);
                min = Vector3.Min(min, point);
                max = Vector3.Max(max, point);
            }
        }

        Vector3 size = max - min;
        if (size.x <= 0f || size.y <= 0f)
            return;

        // 0.85 leaves a margin so the green highlight stays visible.
        float scale = Mathf.Min(
            buttonRect.rect.width / size.x,
            buttonRect.rect.height / size.y
        ) * 0.85f;

        Transform t = preview.transform;
        Vector3 center = (min + max) / 2f;
        Vector3 offset = (center - t.localPosition) * scale;

        t.localScale = Vector3.one * scale;

        Vector3 target = buttonRect.rect.center;
        t.localPosition = target - offset;
    }

    private GameObject Get2DPrefab(int categoryIndex, int optionIndex)
    {
        if (creatureCustomizer2D == null ||
            categoryIndex >= creatureCustomizer2D.partSlots.Length)
            return null;

        GameObject[] options =
            creatureCustomizer2D.partSlots[categoryIndex].options;

        if (options == null || optionIndex >= options.Length)
            return null;

        return options[optionIndex];
    }

    // Called when an option button is clicked.
    public void SelectOption(int optionIndex)
    {
        creatureCustomizer.SelectPart(selectedCategory, optionIndex);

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