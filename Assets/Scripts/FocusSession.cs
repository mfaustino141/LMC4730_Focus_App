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

    public static int DurationSeconds { get; private set; }

    public static void Begin(int hours, int minutes)
    {
        DurationSeconds = Mathf.Max(0, hours * 3600 + minutes * 60);
    }
}