
using UnityEngine;
using DG.Tweening;

public class UIRotate : MonoBehaviour
{
    [SerializeField] private float duration = 1f;
    [SerializeField] private bool clockwise = true;
    [SerializeField] private bool ignoreTimeScale = true;

    private Tween rotationTween;

    private void OnEnable()
    {
        StartRotation();
    }

    public void StartRotation()
    {
        StopRotation();

        float angle = clockwise ? -360f : 360f;

        rotationTween = transform
            .DOLocalRotate(
                new Vector3(0f, 0f, angle),
                duration,
                RotateMode.LocalAxisAdd)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Restart)
            .SetUpdate(ignoreTimeScale);
    }

    public void StopRotation()
    {
        rotationTween?.Kill();
        rotationTween = null;
    }

    private void OnDisable()
    {
        StopRotation();
    }
}
