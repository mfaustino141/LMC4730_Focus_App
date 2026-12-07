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
            if (errorText != null) errorText.text = "Please set a time greater than 0.";
            return;
        }

        if (errorText != null) errorText.text = "";

        FocusSession.Begin(hours, minutes);
        SceneManager.LoadScene(FocusSession.TimerScene);
    }
}