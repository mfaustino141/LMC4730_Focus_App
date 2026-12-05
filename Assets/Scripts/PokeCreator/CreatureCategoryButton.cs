
using UnityEngine;

public class CreatureCategoryButton : MonoBehaviour
{
    public CreatureCustomizationUI customizationUI;

    public int categoryIndex;

    public void OnClick()
    {
        customizationUI.ShowCategory(categoryIndex);
    }
}
