using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Remembers which customization parts the player has unlocked.
/// A part with an empty ID is always available.
/// Unlocks are saved with PlayerPrefs so they persist between sessions.
/// IDs must not contain the '|' character.
/// </summary>
public static class PartUnlocks
{
    private const string PrefsKey = "UnlockedParts";

    private static HashSet<string> unlocked;

    private static void EnsureLoaded()
    {
        if (unlocked != null)
            return;

        unlocked = new HashSet<string>();

        string saved = PlayerPrefs.GetString(PrefsKey, "");

        if (string.IsNullOrEmpty(saved))
            return;

        foreach (string id in saved.Split('|'))
        {
            if (!string.IsNullOrEmpty(id))
                unlocked.Add(id);
        }
    }

    private static void Save()
    {
        PlayerPrefs.SetString(PrefsKey, string.Join("|", unlocked));
        PlayerPrefs.Save();
    }

    /// <summary>True if the part is unlocked (or has no ID, meaning always available).</summary>
    public static bool IsUnlocked(string id)
    {
        if (string.IsNullOrEmpty(id))
            return true;

        EnsureLoaded();
        return unlocked.Contains(id);
    }

    /// <summary>Unlocks a part. Does nothing for an empty ID or one already unlocked.</summary>
    public static void Unlock(string id)
    {
        if (string.IsNullOrEmpty(id))
            return;

        EnsureLoaded();

        if (unlocked.Add(id))
            Save();
    }

    /// <summary>Clears all unlocks. Handy for testing.</summary>
    public static void ResetAll()
    {
        unlocked = new HashSet<string>();
        PlayerPrefs.DeleteKey(PrefsKey);
        PlayerPrefs.Save();
    }
}