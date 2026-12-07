using UnityEngine;

/// <summary>
/// Static holder for focus session data. Static fields survive scene loads,
/// so the setup scene can write the duration and the timer scene can read it.
/// </summary>
public static class FocusSession
{
    // Scene names (must match the names in File > Build Settings)
    public const string MainScene = "OutdoorView";
    public const string TimerScene = "FocusSession";
    public const string CompleteScene = "SessionComplete";


    // ---- Reward tuning ----
    public const int SecondsPerReward = 30;
    public const int ApricornsPerReward = 5;
    public const float CompletionMultiplier = 1.5f;
    public const int SecondsPerSitrusBerry = 100; // 1 berry per 10 minutes
    public const int MinSitrusBerries = 1;

    public static int DurationSeconds { get; private set; }

    public static void Begin(int hours, int minutes)
    {
        DurationSeconds = Mathf.Max(0, hours * 3600 + minutes * 60);
    }

    /// <summary>5 apricorns for every full 30 seconds that have elapsed.</summary>
    public static int CalculateApricorns(int elapsedSeconds)
    {
        return (elapsedSeconds / SecondsPerReward) * ApricornsPerReward;
    }

    /// <summary>Apricorns for the whole session, with the completion bonus.</summary>
    public static int CalculateCompletionApricorns()
    {
        return Mathf.FloorToInt(CalculateApricorns(DurationSeconds) * CompletionMultiplier);
    }

    public static int CalculateSitrusBerries()
    {
        return Mathf.Max(MinSitrusBerries, DurationSeconds / SecondsPerSitrusBerry);
    }
}