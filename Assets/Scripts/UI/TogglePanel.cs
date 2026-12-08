using UnityEngine;

/// <summary>
/// Opens/closes a panel. Clicking the toggle button again, or clicking
/// anywhere outside the panel (via a full-screen invisible blocker), closes it.
/// Works for mouse and touch, with either input system.
/// </summary>
public class TogglePanel : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private GameObject blocker; // full-screen transparent Button, behind the panel

    private void Start()
    {
        Close();
    }

    // Hook to the toggle button's OnClick
    public void Toggle()
    {
        if (panel.activeSelf) Close();
        else Open();
    }

    public void Open()
    {
        blocker.SetActive(true);
        panel.SetActive(true);
    }

    // Also hook to the blocker's OnClick
    public void Close()
    {
        panel.SetActive(false);
        blocker.SetActive(false);
    }
}