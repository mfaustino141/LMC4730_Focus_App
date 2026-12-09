using System.Collections.Generic;
using UnityEngine;

/// <summary>One reward part shown in the popup.</summary>
[System.Serializable]
public class RewardPart
{
    // The 2D part prefab shown in the popup.
    public GameObject partPrefab;

    // Optional display name. Falls back to the prefab's name.
    public string partName;

    // Unique ID that unlocks the matching customizer option, e.g. "ears_fox".
    public string unlockId;
}

[System.Serializable]
public class WildCreatureEntry
{
    public string creatureName;

    // The 2D creature that wanders onto the screen.
    public GameObject wanderPrefab;

    // Every part in this list is shown when this creature visits.
    public List<RewardPart> rewards = new List<RewardPart>();

    // Old single-reward fields, kept (hidden) so existing data isn't lost.
    // They are only used if the rewards list above is empty.
    [HideInInspector] public GameObject rewardPartPrefab;
    [HideInInspector] public string rewardPartName;

    /// <summary>Returns all valid rewards for this creature.</summary>
    public List<RewardPart> GetRewards()
    {
        List<RewardPart> result = new List<RewardPart>();

        foreach (RewardPart reward in rewards)
        {
            if (reward != null && reward.partPrefab != null)
                result.Add(reward);
        }

        // Fall back to the old single-reward fields.
        if (result.Count == 0 && rewardPartPrefab != null)
        {
            result.Add(new RewardPart
            {
                partPrefab = rewardPartPrefab,
                partName = rewardPartName
            });
        }

        return result;
    }
}