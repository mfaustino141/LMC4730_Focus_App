using TMPro;
using UnityEngine;

/// <summary>Shows the player's apricorn total. Attach to a TMP_Text object (e.g. in the main menu).</summary>
[RequireComponent(typeof(TMP_Text))]
public class CurrencyDisplay : MonoBehaviour
{
    private void OnEnable()
    {
        GetComponent<TMP_Text>().text = $"Apricorns: {CurrencyManager.Apricorns}";
    }
}