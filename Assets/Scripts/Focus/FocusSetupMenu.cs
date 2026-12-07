using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Attach to an object in your main scene. Assign the two WheelPickers
/// and call OnStartPressed() from the Start button's OnClick event.
/// Set each wheel's starting value with its "Default Value" field in the Inspector.
/// </summary>
public class FocusSetupMenu : MonoBehaviour
{
    [SerializeField] private WheelPicker hoursWheel;
    [SerializeField] private WheelPicker minutesWheel;
    [SerializeField] private TMP_Text errorText; // optional

    [Header("Error message")]
    [SerializeField] private float errorVisibleTime = 1.5f;
    [SerializeField] private float errorFadeTime = 1f;

    private Coroutine errorRoutine;

    private void Start()
    {
        if (errorText != null) errorText.text = "";
    }

    public void OnStartPressed()
    {
        int hours = Mathf.Clamp(hoursWheel.Value, 0, 23);
        int minutes = Mathf.Clamp(minutesWheel.Value, 0, 59);

        if (hours == 0 && minutes == 0)
        {
            ShowError("Please set a time greater than 0.");
            return;
        }

        if (errorText != null) errorText.text = "";

        FocusSession.Begin(hours, minutes);
        SceneManager.LoadScene(FocusSession.TimerScene);
    }
    private void ShowError(string message)
    {
        if (errorText == null) return;
        if (errorRoutine != null) StopCoroutine(errorRoutine);
        errorRoutine = StartCoroutine(FadeError(message));
    }

    private IEnumerator FadeError(string message)
    {
        errorText.text = message;
        Color c = errorText.color;
        c.a = 1f;
        errorText.color = c;

        yield return new WaitForSecondsRealtime(errorVisibleTime);

        for (float t = 0f; t < errorFadeTime; t += Time.unscaledDeltaTime)
        {
            c.a = 1f - t / errorFadeTime;
            errorText.color = c;
            yield return null;
        }

        errorText.text = "";
        errorRoutine = null;
    }
}