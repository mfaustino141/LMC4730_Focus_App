using UnityEngine;

[System.Serializable]
public class WildCreatureEntry
{
    public string creatureName;

    // The 2D creature that wanders onto the screen.
    public GameObject wanderPrefab;

    // The 2D part prefab shown in the popup.
    public GameObject rewardPartPrefab;

    // Optional display name. Falls back to the prefab's name.
    public string rewardPartName;
}