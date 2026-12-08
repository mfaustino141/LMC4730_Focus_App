using UnityEngine;

public class DebugOnly : MonoBehaviour
{
    private void Awake()
    {
        if (!Debug.isDebugBuild)
            gameObject.SetActive(false);
    }
}