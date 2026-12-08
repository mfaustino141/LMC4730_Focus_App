using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// A snapping vertical wheel picker (like a timer's hours/minutes wheels).
/// Put on an object with a ScrollRect + RectMask2D. Assign Content and an item prefab.
/// Content: anchors top-stretch, pivot (0.5, 1).
/// </summary>
[RequireComponent(typeof(ScrollRect))]
public class WheelPicker : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    [Header("Setup")]
    [SerializeField] TMP_Text itemPrefab;
    [SerializeField] int minValue = 0;
    [SerializeField] int maxValue = 23;
    [SerializeField] int defaultValue = 0;
    [SerializeField] string format = "00";

    [Header("Look & feel")]
    [SerializeField] float itemHeight = 60f;
    [SerializeField] float fontSize = 32f;
    [SerializeField] float snapSpeed = 12f;
    [SerializeField] float snapVelocityThreshold = 60f;
    [SerializeField] Color selectedColor = Color.white;
    [SerializeField] Color normalColor = new Color(1f, 1f, 1f, 0.35f);
    [SerializeField] float selectedScale = 1.15f;

    public event Action<int> ValueChanged;
    public int Value => minValue + currentIndex;

    ScrollRect scrollRect;
    RectTransform content;
    readonly List<TMP_Text> items = new List<TMP_Text>();
    int currentIndex = -1;
    bool dragging;
    bool built;
    int pendingIndex = -1;

    void Awake()
    {
        scrollRect = GetComponent<ScrollRect>();
        content = scrollRect.content;
        scrollRect.vertical = true;
        scrollRect.horizontal = false;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;
    }

    void Start()
    {
        Build();
        int startIndex = pendingIndex >= 0
            ? pendingIndex
            : Mathf.Clamp(defaultValue, minValue, maxValue) - minValue;
        SetIndex(startIndex, instant: true);
    }

    void Build()
    {
        float viewHeight = ((RectTransform)transform).rect.height;
        float pad = (viewHeight - itemHeight) * 0.5f;
        int count = maxValue - minValue + 1;

        content.sizeDelta = new Vector2(content.sizeDelta.x, count * itemHeight + pad * 2f);

        for (int i = 0; i < count; i++)
        {
            TMP_Text t = Instantiate(itemPrefab, content);
            t.text = (minValue + i).ToString(format);
            t.alignment = TextAlignmentOptions.Center;
            t.fontSize = fontSize;

            RectTransform rt = t.rectTransform;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(0f, itemHeight);
            rt.anchoredPosition = new Vector2(0f, -(pad + i * itemHeight));

            items.Add(t);
        }
        built = true;
    }

    void Update()
    {
        if (!built) return;

        // Which item is closest to the center?
        int index = Mathf.Clamp(Mathf.RoundToInt(content.anchoredPosition.y / itemHeight), 0, items.Count - 1);
        if (index != currentIndex)
        {
            currentIndex = index;
            RefreshVisuals();
            ValueChanged?.Invoke(Value);
        }

        // Snap once the user lets go and the inertia has mostly died down.
        if (!dragging && Mathf.Abs(scrollRect.velocity.y) < snapVelocityThreshold)
        {
            scrollRect.velocity = Vector2.zero;
            float targetY = currentIndex * itemHeight;
            Vector2 pos = content.anchoredPosition;
            pos.y = Mathf.Lerp(pos.y, targetY, Time.unscaledDeltaTime * snapSpeed);
            if (Mathf.Abs(pos.y - targetY) < 0.1f) pos.y = targetY;
            content.anchoredPosition = pos;
        }
    }

    void RefreshVisuals()
    {
        for (int i = 0; i < items.Count; i++)
        {
            bool selected = i == currentIndex;
            items[i].color = selected ? selectedColor : normalColor;
            items[i].rectTransform.localScale = Vector3.one * (selected ? selectedScale : 1f);
        }
    }

    /// <summary>Set the wheel to a value (e.g. a default of 5 minutes).</summary>
    public void SetValue(int value, bool instant = true)
    {
        SetIndex(Mathf.Clamp(value, minValue, maxValue) - minValue, instant);
    }

    void SetIndex(int index, bool instant)
    {
        if (!built) { pendingIndex = index; return; }
        index = Mathf.Clamp(index, 0, items.Count - 1);
        scrollRect.velocity = Vector2.zero;
        content.anchoredPosition = new Vector2(content.anchoredPosition.x, index * itemHeight);
        currentIndex = index;
        RefreshVisuals();
    }

    public void OnBeginDrag(PointerEventData eventData) => dragging = true;
    public void OnEndDrag(PointerEventData eventData) => dragging = false;
}