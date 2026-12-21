using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

[RequireComponent(typeof(Slider))]
public class UISlider : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text percentageText;

    [Header("Slider Settings")]
    [SerializeField, Range(0f, 100f)]
    private float startPercentage = 0f;

    [Header("Animation Settings")]
    [SerializeField, Min(0f)]
    private float duration = 0.75f;

    [SerializeField] private Ease animationEase = Ease.OutCubic;
    [SerializeField] private bool ignoreTimeScale = true;

    private Slider slider;
    private Tween progressTween;

    public float CurrentPercentage => slider != null
        ? slider.value
        : startPercentage;

    private void Awake()
    {
        slider = GetComponent<Slider>();

        slider.minValue = 0f;
        slider.maxValue = 100f;
        slider.wholeNumbers = false;

        ApplyValue(startPercentage);
    }

    public void SetPercentage(float percentage)
    {
        percentage = Mathf.Clamp(percentage, 0f, 100f);

        StopAnimation();

        if (duration <= 0f || !isActiveAndEnabled)
        {
            ApplyValue(percentage);
            return;
        }

        progressTween = DOTween.To(
                () => slider.value,
                ApplyValue,
                percentage,
                duration)
            .SetEase(animationEase)
            .SetUpdate(ignoreTimeScale);
    }

    public void SetPercentageInstant(float percentage)
    {
        StopAnimation();

        ApplyValue(Mathf.Clamp(percentage, 0f, 100f));
    }

    public void ResetProgress()
    {
        SetPercentageInstant(0f);
    }

    private void ApplyValue(float value)
    {
        slider.value = value;

        if (percentageText != null)
        {
            percentageText.SetText(
                "{0}%", Mathf.RoundToInt(slider.value));
        }
    }

    private void StopAnimation()
    {
        progressTween?.Kill();
        progressTween = null;
    }

    private void OnDisable()
    {
        StopAnimation();
    }
}