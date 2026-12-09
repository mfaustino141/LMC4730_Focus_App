using UnityEngine;

/// <summary>
/// Static currency storage.
/// - Apricorns are permanent and saved with PlayerPrefs.
/// - Sitrus berries are temporary: they only exist for the SessionComplete
///   scene and are never saved.
/// </summary>
public static class CurrencyManager
{
    private const string ApricornKey = "apricorns";

    // ---------- Apricorns (persistent) ----------
    public static int Apricorns => PlayerPrefs.GetInt(ApricornKey, 0);

    public static void AddApricorns(int amount)
    {
        if (amount <= 0) return;
        PlayerPrefs.SetInt(ApricornKey, Apricorns + amount);
        PlayerPrefs.Save();
    }

    public static bool TrySpendApricorns(int amount)
    {
        if (amount < 0 || Apricorns < amount) return false;
        PlayerPrefs.SetInt(ApricornKey, Apricorns - amount);
        PlayerPrefs.Save();
        return true;
    }

    // ---------- Sitrus berries (temporary, never saved) ----------
    public static int SitrusBerries { get; private set; }

    public static void GrantSitrusBerries(int amount)
    {
        SitrusBerries = Mathf.Max(0, amount);
    }

    public static bool TrySpendSitrusBerry(int amount = 1)
    {
        if (amount < 0 || SitrusBerries < amount) return false;
        SitrusBerries -= amount;
        return true;
    }

    public static void ClearSitrusBerries()
    {
        SitrusBerries = 0;
    }

    // ---------- Last session summary (for the results screen) ----------
    public static int LastSessionApricorns { get; set; }

    // Resets all currency to its starting state.
    public static void ResetAll()
    {
        PlayerPrefs.SetInt(ApricornKey, 0);
        PlayerPrefs.Save();

        SitrusBerries = 0;
        LastSessionApricorns = 0;
    }
}