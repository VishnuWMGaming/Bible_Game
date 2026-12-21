
using UnityEngine;
using DG.Tweening;

[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public sealed class UISlideAnimation : MonoBehaviour
{
    public enum SlideDirection
    {
        BottomToTop,
        TopToBottom,
        LeftToRight,
        RightToLeft
    }

    [Header("Slide Settings")]
    [SerializeField]
    private SlideDirection direction = SlideDirection.BottomToTop;

    [SerializeField, Min(0f)]
    private float slideDistance = 500f;

    [SerializeField, Min(0f)]
    private float duration = 0.5f;

    [Header("Easing Settings")]
    [SerializeField] private Ease showEase = Ease.OutCubic;
    [SerializeField] private Ease hideEase = Ease.InCubic;

    [Header("Behaviour Settings")]
    [SerializeField] private bool startHidden = true;
    [SerializeField] private bool ignoreTimeScale = true;

    private RectTransform rectTransform;
    private Tween activeTween;

    private Vector2 shownPosition;
    private Vector2 hiddenPosition;

    public bool IsShown { get; private set; }

    public bool IsAnimating =>
        activeTween != null &&
        activeTween.IsActive() &&
        activeTween.IsPlaying();

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        shownPosition = rectTransform.anchoredPosition;

        CalculateHiddenPosition();

        SetPositionInstantly(!startHidden);
    }

    private void CalculateHiddenPosition()
    {
        Vector2 offset = direction switch
        {
            SlideDirection.BottomToTop => Vector2.down,
            SlideDirection.TopToBottom => Vector2.up,
            SlideDirection.LeftToRight => Vector2.left,
            SlideDirection.RightToLeft => Vector2.right,
            _ => Vector2.zero
        };

        hiddenPosition = shownPosition + offset * slideDistance;
    }

    #region Public Methods

    public void Show()
    {
        Animate(true);
    }

    public void Hide()
    {
        Animate(false);
    }

    public void Toggle()
    {
        Animate(!IsShown);
    }

    public void ShowInstantly()
    {
        SetPositionInstantly(true);
    }

    public void HideInstantly()
    {
        SetPositionInstantly(false);
    }

    #endregion

    private void Animate(bool show)
    {
        if (!isActiveAndEnabled)
            return;

        if (IsAnimating && IsShown == show)
            return;

        KillTween();

        IsShown = show;

        Vector2 targetPosition = show
            ? shownPosition
            : hiddenPosition;

        if (duration <= 0f ||
            rectTransform.anchoredPosition == targetPosition)
        {
            SetPositionInstantly(show);
            return;
        }

        activeTween = rectTransform
            .DOAnchorPos(targetPosition, duration)
            .SetEase(show ? showEase : hideEase)
            .SetUpdate(ignoreTimeScale)
            .SetAutoKill(true)
            .SetRecyclable(false)
            .OnComplete(() => activeTween = null);
    }

    private void SetPositionInstantly(bool show)
    {
        if (rectTransform == null)
            return;

        KillTween();

        IsShown = show;

        rectTransform.anchoredPosition = show
            ? shownPosition
            : hiddenPosition;
    }

    private void KillTween()
    {
        activeTween?.Kill();
        activeTween = null;
    }

    private void OnDisable()
    {
        SetPositionInstantly(IsShown);
    }
}
