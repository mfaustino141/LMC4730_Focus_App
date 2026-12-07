using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

/// <summary>
/// Attach to an object in the SessionComplete scene.
/// Shows rewards and warns the player before they leave with unspent berries.
/// </summary>
public class SessionCompleteController : MonoBehaviour
{
    //[SerializeField] private TMP_Text apricornsEarnedText;
    [SerializeField] private TMP_Text berriesText;
    [SerializeField] private GameObject confirmLeavePopup;

    private void Start()
    {
        confirmLeavePopup.SetActive(false);
        Refresh();
    }

    private void Update()
    {
        // Escape key / Android back button
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (confirmLeavePopup.activeSelf) CancelLeave();
            else OnLeavePressed();
        }
    }

    private void Refresh()
    {
        //apricornsEarnedText.text = $"+{CurrencyManager.LastSessionApricorns} Apricorns";
        berriesText.text = $"Sitrus Berries: {CurrencyManager.SitrusBerries}";
    }

    // Call this when the befriending feature spends a berry
    public void SpendBerry()
    {
        if (CurrencyManager.TrySpendSitrusBerry(1))
            Refresh();
    }

    // Hook to the "Leave" / "Back" button
    public void OnLeavePressed()
    {
        if (CurrencyManager.SitrusBerries > 0)
            confirmLeavePopup.SetActive(true);
        else
            LeaveScene();
    }

    // Hook to the popup's "Yes, leave" button
    public void ConfirmLeave()
    {
        CurrencyManager.ClearSitrusBerries();
        LeaveScene();
    }

    // Hook to the popup's "Stay" button
    public void CancelLeave()
    {
        confirmLeavePopup.SetActive(false);
    }

    private void LeaveScene()
    {
        SceneManager.LoadScene(FocusSession.MainScene);
    }
}