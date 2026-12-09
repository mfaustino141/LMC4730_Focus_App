using UnityEngine;

public class ResetGameData : MonoBehaviour
{
    [Header("References")]
    public GameObject confirmPanel;

    private void Start()
    {
        if (confirmPanel != null)
            confirmPanel.SetActive(false);
    }

    public void AskToReset()
    {
        if (confirmPanel != null)
            confirmPanel.SetActive(true);
    }

    public void ConfirmReset()
    {
        CreatureSession.ResetAll();
        CurrencyManager.ResetAll();
        PartUnlocks.ResetAll();

        if (confirmPanel != null)
            confirmPanel.SetActive(false);

        Debug.Log("All game data reset.");
    }

    public void CancelReset()
    {
        if (confirmPanel != null)
            confirmPanel.SetActive(false);
    }
}