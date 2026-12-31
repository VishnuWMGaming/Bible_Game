using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(TMP_Dropdown))]
public sealed class UIScrollDown : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField, Min(0.01f)] private float duration = 0.22f;
    [SerializeField] private RectTransform arrow;
    [SerializeField, Min(0f)] private float captionSlide = 8f;

    private TMP_Dropdown dropdown;
    private RectTransform caption;

    private Vector2 captionOrigin;
    private Quaternion arrowOrigin;

    private float arrowProgress;
    private float captionProgress = 1f;

    public event Action<int, string> OnSelected;

    private TMP_Dropdown Control
    {
        get
        {
            if (!dropdown)
            {
                dropdown = GetComponent<TMP_Dropdown>();

                dropdown.alphaFadeSpeed = Mathf.Max(0.01f, duration);

                dropdown.onValueChanged.AddListener(HandleSelection);

                if (!arrow)
                    arrow = transform.Find("Arrow") as RectTransform;

                if (arrow)
                    arrowOrigin = arrow.localRotation;

                if (dropdown.captionText)
                {
                    caption = dropdown.captionText.rectTransform;
                    captionOrigin = caption.anchoredPosition;
                }
            }

            return dropdown;
        }
    }

    public int SelectedIndex =>
        Valid(Control.value) ? Control.value : -1;

    public string SelectedValue =>
        SelectedIndex < 0
            ? string.Empty
            : Control.options[SelectedIndex].text ?? string.Empty;

    public bool IsOpen => Control.IsExpanded;

    private void Awake()
    {
        _ = Control;
    }

    private bool Valid(int index)
    {
        return index >= 0 && index < Control.options.Count;
    }

    #region Initialization

    public void Initialize(
        IReadOnlyList<string> options,
        int defaultIndex = -1)
    {
        var ui = Control;

        if (ui.IsExpanded)
            ui.Hide();

        ResetVisuals();

        ui.ClearOptions();

        int count = options?.Count ?? 0;

        ui.interactable = count > 0;

        if (count > 0)
        {
            List<string> names = new List<string>(count);

            for (int i = 0; i < count; i++)
            {
                names.Add(options[i] ?? string.Empty);
            }

            ui.AddOptions(names);

            int fallback = ui.placeholder ? -1 : 0;

            ui.SetValueWithoutNotify(
                Valid(defaultIndex) ? defaultIndex : fallback);
        }

        ui.RefreshShownValue();
    }

    public void Clear()
    {
        Initialize(null);
    }

    #endregion

    #region Selection

    public void Select(int index, bool notify = true)
    {
        if (!Valid(index))
            return;

        Close();

        if (notify)
            Control.value = index;
        else
            Control.SetValueWithoutNotify(index);
    }

    private void HandleSelection(int index)
    {
        if (!Valid(index))
            return;

        if (caption && isActiveAndEnabled && captionSlide > 0f)
        {
            captionProgress = 0f;

            caption.anchoredPosition =
                captionOrigin + Vector2.down * captionSlide;
        }

        OnSelected?.Invoke(
            index,
            Control.options[index].text ?? string.Empty);
    }

    #endregion

    #region Dropdown Controls

    public void Open()
    {
        if (isActiveAndEnabled &&
            Control.isActiveAndEnabled &&
            Control.IsInteractable() &&
            Control.options.Count > 0 &&
            !IsOpen)
        {
            Control.Show();
        }
    }

    public void Close()
    {
        if (IsOpen)
            Control.Hide();
    }

    public void Toggle()
    {
        if (IsOpen)
            Close();
        else
            Open();
    }

    public void SetValue(int index, bool notify = false)
    {
        Select(index, notify);
    }

    public void SetValue(string value, bool notify = false)
    {
        int index = Control.options.FindIndex(option =>
            string.Equals(option.text, value, StringComparison.OrdinalIgnoreCase));

        if (index >= 0)
            Select(index, notify);
    }

    #endregion

    #region Animation

    private void LateUpdate()
    {
        float step = Time.unscaledDeltaTime /
                     Mathf.Max(0.01f, duration);

        float target = IsOpen ? 1f : 0f;

        // Smooth arrow rotation
        if (arrow && arrowProgress != target)
        {
            arrowProgress = Mathf.MoveTowards(
                arrowProgress,
                target,
                step);

            float angle = Mathf.SmoothStep(
                0f,
                180f,
                arrowProgress);

            arrow.localRotation =
                arrowOrigin * Quaternion.Euler(0f, 0f, angle);
        }

        // Smooth selected text animation
        if (caption && captionProgress < 1f)
        {
            captionProgress = Mathf.Min(
                1f,
                captionProgress + step);

            float remaining = 1f - captionProgress;

            caption.anchoredPosition =
                captionOrigin +
                Vector2.down *
                (captionSlide * remaining * remaining * remaining);
        }
    }

    private void ResetVisuals()
    {
        if (arrow && arrowProgress > 0f)
            arrow.localRotation = arrowOrigin;

        if (caption && captionProgress < 1f)
            caption.anchoredPosition = captionOrigin;

        arrowProgress = 0f;
        captionProgress = 1f;
    }

    #endregion

    public void RemoveAllListeners()
    {
        OnSelected = null;
    }

    private void OnDisable()
    {
        ResetVisuals();
    }

    private void OnDestroy()
    {
        if (dropdown)
            dropdown.onValueChanged.RemoveListener(HandleSelection);
    }
}