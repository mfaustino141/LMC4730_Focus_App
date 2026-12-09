using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class SessionCompleteSequence : MonoBehaviour
{
    [Header("Possible visitors")]
    public List<WildCreatureEntry> wildCreatures = new List<WildCreatureEntry>();

    [Header("Wandering creature")]
    public RectTransform creatureParent;
    public float edgeMargin = 200f;

    // Optional: the wander settings (speed, idle times) of your main screen's
    // Creature2D prefab. If assigned, every visitor copies them.
    public CreatureWander2D wanderSettingsTemplate;

    [Header("Reward button")]
    public Button rewardButton;            // pressing this opens the popup
    public float buttonDelay = 0f;         // seconds before the button appears

    [Header("Reward popup")]
    public GameObject popupPanel;

    [Tooltip("The ScrollRect inside the popup. Its Viewport should have a Mask or RectMask2D.")]
    public ScrollRect scrollRect;

    [Tooltip("The ScrollRect's Content object. Must be a child of the Viewport.")]
    public RectTransform contentParent;

    [Tooltip("If on, the script sets up Content as a single-column vertical list.")]
    public bool autoConfigureContent = true;

    [Header("Row layout (one part per row)")]
    [Tooltip("Height of each row.")]
    public float rowHeight = 160f;

    [Tooltip("Width of the left area where the part image sits.")]
    public float partAreaWidth = 160f;

    [Tooltip("Gap between the image area and the label.")]
    public float labelGap = 20f;

    [Tooltip("Space between rows.")]
    public float rowSpacing = 10f;

    [Tooltip("Space around the whole list, in pixels.")]
    public int padding = 20;

    [Header("Part display")]
    [Tooltip("Shrinks/enlarges each part so it fits its image area, then " +
             "multiplies by Part Scale.")]
    public bool fitPartToArea = true;
    public float partScale = 1f;

    [Header("Label")]
    [Tooltip("Optional. A TMP_Text to copy for each part's name label. " +
             "If empty, a basic white label is created automatically.")]
    public TMP_Text labelTemplate;
    public float labelFontSize = 32f;

    [Tooltip("Shown in the popup when the player has no new parts to receive.")]
    public string nothingNewMessage = "Nothing new this time";

    [Header("After the popup")]
    public string nextSceneName = "MainScene";

    private WildCreatureEntry chosen;
    private bool popupShown;
    private readonly List<GameObject> spawnedRows = new List<GameObject>();

    // Rewards the player didn't already have. Only these are shown in the popup.
    private readonly List<RewardPart> newRewards = new List<RewardPart>();

    private IEnumerator Start()
    {
        if (popupPanel != null)
            popupPanel.SetActive(false);

        if (rewardButton != null)
        {
            rewardButton.gameObject.SetActive(false);
            rewardButton.onClick.AddListener(ShowReward);
        }

        chosen = PickRandomEntry();

        if (chosen == null)
        {
            Debug.LogWarning("No valid wild creatures in the list.");
            Continue();
            yield break;
        }

        SpawnVisitor(chosen);

        // This creature has appeared, so its reward parts become available
        // in the customizer. Work out which ones are new BEFORE unlocking them,
        // so parts the player already had aren't shown again.
        newRewards.Clear();

        foreach (RewardPart reward in chosen.GetRewards())
        {
            // A reward with no ID can't be tracked, so it always counts as new.
            bool isNew = string.IsNullOrEmpty(reward.unlockId) ||
                         !PartUnlocks.IsUnlocked(reward.unlockId);

            if (isNew)
                newRewards.Add(reward);

            PartUnlocks.Unlock(reward.unlockId);
        }

        if (buttonDelay > 0f)
            yield return new WaitForSeconds(buttonDelay);

        if (rewardButton != null)
            rewardButton.gameObject.SetActive(true);
    }

    private WildCreatureEntry PickRandomEntry()
    {
        List<WildCreatureEntry> valid = new List<WildCreatureEntry>();

        foreach (WildCreatureEntry entry in wildCreatures)
        {
            if (entry != null && entry.wanderPrefab != null)
                valid.Add(entry);
        }

        if (valid.Count == 0)
            return null;

        return valid[Random.Range(0, valid.Count)];
    }

    private void SpawnVisitor(WildCreatureEntry entry)
    {
        Canvas.ForceUpdateCanvases();

        Rect bounds = creatureParent.rect;
        bounds.xMin += edgeMargin;
        bounds.xMax -= edgeMargin;
        bounds.yMin += edgeMargin;
        bounds.yMax -= edgeMargin;

        GameObject obj = Instantiate(entry.wanderPrefab, creatureParent);

        RectTransform rect = obj.transform as RectTransform;
        if (rect != null)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(
                Random.Range(bounds.xMin, bounds.xMax),
                Random.Range(bounds.yMin, bounds.yMax));
        }

        // Every visitor uses CreatureWander2D, even if the prefab lacks it.
        CreatureWander2D wander = obj.GetComponent<CreatureWander2D>();
        if (wander == null)
            wander = obj.AddComponent<CreatureWander2D>();

        if (wanderSettingsTemplate != null)
        {
            wander.moveSpeed = wanderSettingsTemplate.moveSpeed;
            wander.wanderArea = wanderSettingsTemplate.wanderArea;
            wander.stoppingDistance = wanderSettingsTemplate.stoppingDistance;
            wander.minIdleTime = wanderSettingsTemplate.minIdleTime;
            wander.maxIdleTime = wanderSettingsTemplate.maxIdleTime;
        }

        wander.SetBounds(bounds);

        // Make sure the animation follows this wander script.
        CreatureAnimation2D anim = obj.GetComponent<CreatureAnimation2D>();
        if (anim != null)
            anim.wander = wander;
    }

    // Called by the reward button.
    public void ShowReward()
    {
        if (popupShown)
            return;

        popupShown = true;

        // Only parts the player didn't already have.
        List<RewardPart> rewards = newRewards;

        // An empty list is fine: the popup shows the "nothing new" message.
        if (rewards == null || popupPanel == null || contentParent == null)
        {
            Continue();
            return;
        }

        popupPanel.SetActive(true);

        if (autoConfigureContent)
            ConfigureContent();

        ClearRows();

        if (rewards.Count == 0)
        {
            AddMessageRow(nothingNewMessage);
        }
        else
        {
            foreach (RewardPart reward in rewards)
                AddRewardRow(reward);
        }

        // Let the layout calculate, then start scrolled to the top.
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(contentParent);

        if (scrollRect != null)
        {
            scrollRect.vertical = true;
            scrollRect.horizontal = false;
            scrollRect.verticalNormalizedPosition = 1f;
        }
    }

    // Sets up Content as a single-column list that grows with the number of
    // rows. The ScrollRect only scrolls once Content is taller than the Viewport.
    private void ConfigureContent()
    {
        // Anchor Content to the top, stretched across the viewport width.
        contentParent.anchorMin = new Vector2(0f, 1f);
        contentParent.anchorMax = new Vector2(1f, 1f);
        contentParent.pivot = new Vector2(0.5f, 1f);
        contentParent.anchoredPosition = Vector2.zero;
        contentParent.sizeDelta = new Vector2(0f, 0f);

        // Remove a grid left over from the previous version, if any.
        GridLayoutGroup oldGrid = contentParent.GetComponent<GridLayoutGroup>();
        if (oldGrid != null)
            Destroy(oldGrid);

        VerticalLayoutGroup list = contentParent.GetComponent<VerticalLayoutGroup>();
        if (list == null)
            list = contentParent.gameObject.AddComponent<VerticalLayoutGroup>();

        list.padding = new RectOffset(padding, padding, padding, padding);
        list.spacing = rowSpacing;
        list.childAlignment = TextAnchor.UpperLeft;
        list.childControlWidth = true;
        list.childControlHeight = true;
        list.childForceExpandWidth = true;
        list.childForceExpandHeight = false;

        ContentSizeFitter fitter = contentParent.GetComponent<ContentSizeFitter>();
        if (fitter == null)
            fitter = contentParent.gameObject.AddComponent<ContentSizeFitter>();

        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        if (scrollRect != null)
        {
            scrollRect.content = contentParent;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;
        }
    }

    private void ClearRows()
    {
        foreach (GameObject row in spawnedRows)
        {
            if (row != null)
                Destroy(row);
        }

        spawnedRows.Clear();
    }

    private void AddRewardRow(RewardPart reward)
    {
        // One row: part image on the left, name label on the right.
        GameObject row = new GameObject("RewardRow", typeof(RectTransform));
        row.transform.SetParent(contentParent, false);
        spawnedRows.Add(row);

        LayoutElement le = row.AddComponent<LayoutElement>();
        le.minHeight = rowHeight;
        le.preferredHeight = rowHeight;
        le.flexibleWidth = 1f;

        // The part, centered in the left image area.
        GameObject part = Instantiate(reward.partPrefab, row.transform);

        RectTransform r = part.transform as RectTransform;
        if (r != null)
        {
            r.anchorMin = new Vector2(0f, 0.5f);
            r.anchorMax = new Vector2(0f, 0.5f);
            r.pivot = new Vector2(0.5f, 0.5f);
            r.anchoredPosition = new Vector2(partAreaWidth * 0.5f, 0f);
        }

        float scale = partScale;

        if (fitPartToArea && r != null)
        {
            Vector2 size = r.rect.size;
            if (size.x > 0f && size.y > 0f)
            {
                float fit = Mathf.Min(partAreaWidth / size.x, rowHeight / size.y);
                scale *= fit;
            }
        }

        part.transform.localScale = Vector3.one * scale;

        // The name label fills the rest of the row, to the right of the part.
        TMP_Text label = CreateLabel(
            row.transform,
            partAreaWidth + labelGap,
            TextAlignmentOptions.MidlineLeft);

        label.text = string.IsNullOrEmpty(reward.partName)
            ? reward.partPrefab.name
            : reward.partName;
    }

    // A single full-width, centered line of text (used for "nothing new").
    private void AddMessageRow(string message)
    {
        GameObject row = new GameObject("MessageRow", typeof(RectTransform));
        row.transform.SetParent(contentParent, false);
        spawnedRows.Add(row);

        LayoutElement le = row.AddComponent<LayoutElement>();
        le.minHeight = rowHeight;
        le.preferredHeight = rowHeight;
        le.flexibleWidth = 1f;

        TMP_Text label = CreateLabel(
            row.transform,
            0f,
            TextAlignmentOptions.Center);

        label.text = message;
    }

    private TMP_Text CreateLabel(Transform parent, float leftOffset,
                                 TextAlignmentOptions alignment)
    {
        TMP_Text label;

        if (labelTemplate != null)
        {
            label = Instantiate(labelTemplate, parent);
            label.gameObject.SetActive(true);
        }
        else
        {
            GameObject go = new GameObject("PartName", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            label = go.AddComponent<TextMeshProUGUI>();
            label.fontSize = labelFontSize;
            label.color = Color.white;
            label.textWrappingMode = TextWrappingModes.Normal;
        }

        label.alignment = alignment;

        RectTransform lr = label.rectTransform;
        lr.anchorMin = new Vector2(0f, 0f);
        lr.anchorMax = new Vector2(1f, 1f);
        lr.pivot = new Vector2(0.5f, 0.5f);
        lr.offsetMin = new Vector2(leftOffset, 0f);
        lr.offsetMax = Vector2.zero;

        return label;
    }

    // Hook this to the popup's Continue button.
    public void Continue()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}