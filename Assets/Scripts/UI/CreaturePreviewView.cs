using UnityEngine;

public class CreaturePreviewView : MonoBehaviour
{
    [Header("References")]
    public GameObject creaturePrefab;      // your Creature2D prefab

    [Header("Settings")]
    public float previewScale = 0.5f;
    public bool showCurrentOnStart = false; // true for the selected creature

    private GameObject instance;

    private void Start()
    {
        if (showCurrentOnStart)
        {
            Show(CreatureSession.CurrentCreature);
        }
    }

    // Call with any creature's data. Null clears the preview.
    public void Show(CreatureData data)
    {
        Clear();

        if (data == null)
            return;

        instance = Instantiate(creaturePrefab, transform);

        RectTransform rect = instance.transform as RectTransform;
        if (rect != null)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
        }

        instance.transform.localScale = Vector3.one * previewScale;

        // Previews stand still (the tail and head still animate).
        CreatureWander2D wander = instance.GetComponent<CreatureWander2D>();
        if (wander != null)
            wander.enabled = false;

        // Don't let the preview block clicks on the button underneath.
        CanvasGroup group = instance.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;

        CreatureCustomizer2D customizer = instance.GetComponent<CreatureCustomizer2D>();
        if (customizer != null)
        {
            customizer.buildFromSessionOnStart = false;
            customizer.Build(data);
        }
    }

    public void Clear()
    {
        if (instance != null)
        {
            Destroy(instance);
            instance = null;
        }
    }
}