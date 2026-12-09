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

    [Header("Part popup")]
    public GameObject popupPanel;
    public RectTransform partHolder;
    public TMP_Text partNameLabel;
    public float partScale = 1f;

    [Header("After the popup")]
    public string nextSceneName = "MainScene";

    private WildCreatureEntry chosen;
    private bool popupShown;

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

        //if (rewardButton != null)
        //    rewardButton.gameObject.SetActive(false);

        if (chosen == null || chosen.rewardPartPrefab == null ||
            popupPanel == null || partHolder == null)
        {
            Continue();
            return;
        }

        popupPanel.SetActive(true);

        GameObject part = Instantiate(chosen.rewardPartPrefab, partHolder);

        RectTransform r = part.transform as RectTransform;
        if (r != null)
        {
            r.anchorMin = new Vector2(0.5f, 0.5f);
            r.anchorMax = new Vector2(0.5f, 0.5f);
            r.anchoredPosition = Vector2.zero;
        }

        part.transform.localScale = Vector3.one * partScale;

        if (partNameLabel != null)
        {
            partNameLabel.text = string.IsNullOrEmpty(chosen.rewardPartName)
                ? chosen.rewardPartPrefab.name
                : chosen.rewardPartName;
        }
    }

    // Hook this to the popup's Continue button.
    public void Continue()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}