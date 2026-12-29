
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;
using DG.Tweening;
using System;

public interface IUIButton
{
    void SelectAction(UIButton iButton);
}

public enum ButtonScaleType
{
    None,
    ScaleDown,
    ScaleUp,
    Punch,
    Bounce
}

[RequireComponent(typeof(Button))]
public class UIButton : MonoBehaviour
{
    [SerializeField] TMP_Text buttonText;

    public TMP_Text ButtonText => buttonText;
    public Button GetButton => button;

    [SerializeField]private Button button;

    [Header("UI Settings")]
    [SerializeField] bool isSetAct = false;
    [SerializeField] Sprite mSelectedImg;
    [SerializeField] Color mTextSelectedColor;

    [SerializeField] Sprite mUnSelectedImg;
    [SerializeField] Color mTextUnSelectedColor;

    [Header("Scale Animation Settings")]
    [SerializeField] ButtonScaleType scaleType = ButtonScaleType.None;

    [SerializeField, Range(0.1f, 1f)]
    private float scaleDownValue = 0.9f;

    [SerializeField, Range(1f, 2f)]
    private float scaleUpValue = 1.1f;

    [SerializeField, Min(0.01f)]
    private float animationDuration = 0.25f;

    [Header("Punch Settings")]
    [SerializeField, Range(0f, 1f)]
    private float punchStrength = 0.15f;

    [SerializeField, Min(1)]
    private int vibrato = 5;

    [SerializeField, Range(0f, 1f)]
    private float elasticity = 0.5f;

    [Header("Tween Settings")]
    [SerializeField] Ease scaleDownEase = Ease.OutQuad;
    [SerializeField] Ease scaleUpEase = Ease.OutBack;
    [SerializeField] bool ignoreTimeScale = true;

    [Header("Button Events")]
    public UnityEvent mClickAction;

    public IUIButton callback;

    private Vector3 originalScale;
    private Tween scaleTween;

    #region UNITY_CALLBACKS

    private void Awake()
    {
        button = GetComponent<Button>();
        originalScale = transform.localScale;
    }

    private void OnEnable()
    {
        button.onClick.AddListener(OnButtonClick);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(OnButtonClick);

        StopScaleAnimation();
    }

    #endregion

    #region BUTTON_ACTIONS

    private void OnButtonClick()
    {
        AudioManager.Instance.PlayButton();

        PlayScaleAnimation(() => 
        {
            if (isSetAct)
            {
                SelectAction();
            }

            mClickAction?.Invoke();

            callback?.SelectAction(this);
        });
    }

    public void SelectAction()
    {
        button.image.sprite = mSelectedImg;

        if (buttonText != null)
        {
            buttonText.color = mTextSelectedColor;
        }
    }

    public void UnSelectAction()
    {
        button.image.sprite = mUnSelectedImg;

        if(buttonText != null)
        {
            buttonText.color = mTextUnSelectedColor;
        }
    }

    #endregion

    #region SCALE_ANIMATION

    public void PlayScaleAnimation(Action onfinish = null)
    {
        if (!isActiveAndEnabled)
            return;

        StopScaleAnimation();

        switch (scaleType)
        {
            case ButtonScaleType.None:
                return;

            case ButtonScaleType.ScaleDown:
                scaleTween = CreateScaleTween(scaleDownValue, onfinish);
                break;

            case ButtonScaleType.ScaleUp:
                scaleTween = CreateScaleTween(scaleUpValue, onfinish);
                break;

            case ButtonScaleType.Punch:
                scaleTween = CreatePunchTween(onfinish);
                break;

            case ButtonScaleType.Bounce:
                scaleTween = CreateBounceTween(onfinish);
                break;
        }

        if (scaleTween != null)
        {
            scaleTween
                .SetUpdate(ignoreTimeScale)
                .SetTarget(this)
                .OnKill(() => scaleTween = null);
        }
    }

    private Tween CreateScaleTween(float targetScale,Action onfinish = null)
    {
        return DOTween.Sequence()

            .Append(transform.DOScale(
                originalScale * targetScale,
                animationDuration * 0.4f)
                .SetEase(scaleDownEase))

            .Append(transform.DOScale(
                originalScale,
                animationDuration * 0.6f)
                .SetEase(scaleUpEase))
            .OnComplete(() => onfinish?.Invoke())
            ;
    }

    private Tween CreatePunchTween(Action onfinish = null)
    {
        return transform.DOPunchScale(
            originalScale * punchStrength,
            animationDuration,
            vibrato,
            elasticity)
            .OnComplete(() => onfinish?.Invoke()); 
    }

    private Tween CreateBounceTween(Action onfinish = null)
    {
        return DOTween.Sequence()

            .Append(transform.DOScale(
                originalScale * scaleDownValue,
                animationDuration * 0.3f)
                .SetEase(Ease.OutQuad))

            .Append(transform.DOScale(
                originalScale * scaleUpValue,
                animationDuration * 0.3f)
                .SetEase(Ease.OutQuad))

            .Append(transform.DOScale(
                originalScale,
                animationDuration * 0.4f)
                .SetEase(Ease.OutBounce))
                .OnComplete(()=> onfinish?.Invoke());
    }

    public void StopScaleAnimation()
    {
        scaleTween?.Kill();
        scaleTween = null;

        transform.localScale = originalScale;
    }

    public void SetScaleType(ButtonScaleType type)
    {
        StopScaleAnimation();

        scaleType = type;
    }

    #endregion
}
