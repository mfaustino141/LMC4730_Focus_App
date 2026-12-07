using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Attach to an object in the timer scene. Assign the countdown text and
/// hook the "End Early" button's OnClick to EndEarly().
/// Uses real clock time so it stays accurate if the app is backgrounded.
/// </summary>
public class FocusTimer : MonoBehaviour
{
    [SerializeField] private TMP_Text countdownText;

    private DateTime endTimeUtc;
    private bool finished;

    private void Start()
    {
        endTimeUtc = DateTime.UtcNow.AddSeconds(FocusSession.DurationSeconds);
        UpdateDisplay(FocusSession.DurationSeconds);
    }

    private void Update()
    {
        if (finished) return;

        double remaining = (endTimeUtc - DateTime.UtcNow).TotalSeconds;

        if (remaining <= 0)
        {
            Complete();
            return;
        }

        UpdateDisplay((int)Math.Ceiling(remaining));
    }

    private void UpdateDisplay(int totalSeconds)
    {
        int h = totalSeconds / 3600;
        int m = (totalSeconds % 3600) / 60;
        int s = totalSeconds % 60;

        countdownText.text = h > 0
            ? $"{h:00}:{m:00}:{s:00}"
            : $"{m:00}:{s:00}";
    }

    /// <summary>Whole seconds the timer has counted down so far.</summary>
    private int GetElapsedSeconds()
    {
        double remaining = Math.Max(0, (endTimeUtc - DateTime.UtcNow).TotalSeconds);
        double elapsed = FocusSession.DurationSeconds - remaining;
        return Mathf.Clamp((int)elapsed, 0, FocusSession.DurationSeconds);
    }

    private void Complete()
    {
        if (finished) return;
        finished = true;

        int apricorns = FocusSession.CalculateCompletionApricorns();
        CurrencyManager.AddApricorns(apricorns);
        CurrencyManager.LastSessionApricorns = apricorns;
        CurrencyManager.GrantSitrusBerries(FocusSession.CalculateSitrusBerries());

        SceneManager.LoadScene(FocusSession.CompleteScene);
    }

    // Hook this up to the "End Early" button
    public void EndEarly()
    {
        if (finished) return;
        finished = true;

        int apricorns = FocusSession.CalculateApricorns(GetElapsedSeconds());
        CurrencyManager.AddApricorns(apricorns);
        CurrencyManager.LastSessionApricorns = apricorns;
        CurrencyManager.ClearSitrusBerries(); // no berries for quitting early

        SceneManager.LoadScene(FocusSession.MainScene);
    }

    public void SkipToFiveSeconds()
    {
        DateTime fiveSecondsFromNow = DateTime.UtcNow.AddSeconds(5);

        // Only ever shorten the timer, never extend it
        if (fiveSecondsFromNow < endTimeUtc)
            endTimeUtc = fiveSecondsFromNow;
    }
}