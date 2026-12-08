using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Attach to an object in the timer scene. Assign the countdown text and the
/// popup references, then hook the buttons' OnClick events:
///   End Early button  -> EndEarly()
///   Skip (debug)      -> SkipToFiveSeconds()
///   Popup's Continue  -> ContinueFromPopup()
/// Uses real clock time so it stays accurate if the app is backgrounded.
/// </summary>
public class FocusTimer : MonoBehaviour
{
    [Header("Timer")]
    [SerializeField] private TMP_Text countdownText;

    [Header("Result Popup")]
    [SerializeField] private GameObject resultPopup;
    [SerializeField] private TMP_Text popupMessageText;
    [SerializeField] private TMP_Text popupApricornsText;
    [SerializeField] private TMP_Text popupBerriesText; // can be left empty; hidden on early end

    [Header("End Early Confirmation")]
    [SerializeField] private GameObject confirmEndPopup;
    [SerializeField] private TMP_Text confirmApricornsText;

    private DateTime endTimeUtc;
    private bool finished;
    private string sceneAfterPopup;

    private void Start()
    {
        resultPopup.SetActive(false);
        confirmEndPopup.SetActive(false);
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
        confirmEndPopup.SetActive(false); // timer finished while the confirm popup was open
        UpdateDisplay(0);

        int apricorns = FocusSession.CalculateCompletionApricorns();
        int berries = FocusSession.CalculateSitrusBerries();

        CurrencyManager.AddApricorns(apricorns);
        CurrencyManager.LastSessionApricorns = apricorns;
        CurrencyManager.GrantSitrusBerries(berries);

        ShowPopup(
            "Great job!",
            apricorns,
            berries,
            FocusSession.CompleteScene);
    }

    // Hook this up to the "End Early" button
    public void EndEarly()
    {
        if (finished) return;

        if (confirmApricornsText != null)
            confirmApricornsText.text =
                $"You've earned {FocusSession.CalculateApricorns(GetElapsedSeconds())} Apricorns so far.";

        confirmEndPopup.SetActive(true);
    }
    public void CancelEndEarly()
    {
        confirmEndPopup.SetActive(false);
    }

    // Hook to the confirm popup's "Yes, end session" button
    public void ConfirmEndEarly()
    {
        if (finished) return;
        finished = true;
        confirmEndPopup.SetActive(false);

        int apricorns = FocusSession.CalculateApricorns(GetElapsedSeconds());

        CurrencyManager.AddApricorns(apricorns);
        CurrencyManager.LastSessionApricorns = apricorns;
        CurrencyManager.ClearSitrusBerries(); // no berries for quitting early

        ShowPopup(
            "Nice effort!",
            apricorns,
            -1, // -1 = don't show berries
            FocusSession.MainScene);
    }

    private void ShowPopup(string message, int apricorns, int berries, string nextScene)
    {
        sceneAfterPopup = nextScene;

        popupMessageText.text = message;
        popupApricornsText.text = $"+{apricorns} Apricorns";

        if (popupBerriesText != null)
        {
            bool showBerries = berries >= 0;
            popupBerriesText.gameObject.SetActive(showBerries);
            if (showBerries)
                popupBerriesText.text = $"+{berries} Sitrus Berries";
        }

        resultPopup.SetActive(true);
    }

    public void ContinueFromPopup()
    {
        SceneManager.LoadScene(sceneAfterPopup);
    }

    public void SkipToFiveSeconds()
    {
        if (finished) return;

        DateTime fiveSecondsFromNow = DateTime.UtcNow.AddSeconds(5);

        // Only ever shorten the timer, never extend it
        if (fiveSecondsFromNow < endTimeUtc)
            endTimeUtc = fiveSecondsFromNow;
    }
}