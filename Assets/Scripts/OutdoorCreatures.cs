using System.Collections.Generic;
using UnityEngine;

public class OutdoorCreatures : MonoBehaviour
{
    [Header("References")]
    public RectTransform creatureParent;
    public GameObject creaturePrefab;     // your Creature2D prefab

    [Header("Spawning")]
    public float edgeMargin = 200f;       // keeps creatures away from the edges

    private readonly List<GameObject> spawned = new List<GameObject>();

    private void Start()
    {
        Populate();
    }

    // Rebuilds every creature from the session data.
    public void Populate()
    {
        foreach (GameObject obj in spawned)
        {
            if (obj != null) Destroy(obj);
        }
        spawned.Clear();

        // Make sure the Canvas has its final size before reading it.
        Canvas.ForceUpdateCanvases();

        // Usable area: the parent's rectangle, shrunk by a margin.
        Rect bounds = creatureParent.rect;
        bounds.xMin += edgeMargin;
        bounds.xMax -= edgeMargin;
        bounds.yMin += edgeMargin;
        bounds.yMax -= edgeMargin;

        Debug.Log("Habitat bounds: " + bounds);

        for (int i = 0; i < CreatureSession.Creatures.Length; i++)
        {
            CreatureData data = CreatureSession.Creatures[i];

            if (data == null)
                continue;

            GameObject obj = Instantiate(creaturePrefab, creatureParent);

            RectTransform rect = obj.transform as RectTransform;
            if (rect != null)
            {
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = new Vector2(
                    Random.Range(bounds.xMin, bounds.xMax),
                    Random.Range(bounds.yMin, bounds.yMax));
            }

            CreatureWander2D wander = obj.GetComponent<CreatureWander2D>();
            if (wander != null)
            {
                wander.SetBounds(bounds);
            }

            CreatureCustomizer2D customizer =
                obj.GetComponent<CreatureCustomizer2D>();

            if (customizer != null)
            {
                customizer.buildFromSessionOnStart = false;
                customizer.Build(data);
            }

            spawned.Add(obj);
        }

        Debug.Log("Spawned " + spawned.Count + " creatures");
    }
}