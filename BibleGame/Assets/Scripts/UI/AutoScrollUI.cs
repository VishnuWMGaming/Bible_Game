using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

[RequireComponent(typeof(ScrollRect))]
public class AutoScrollUI : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private RectTransform defaultUser;
    [SerializeField, Min(0)] private int skipFirstItems = 3;
    [SerializeField, Min(0f)] private float duration = 0.5f;
    [SerializeField] private Ease ease = Ease.OutCubic;

    private ScrollRect scrollRect;
    public  Transform Content => scrollRect.content;
    private Tween scrollTween;

    private void Awake()
    {
        scrollRect = GetComponent<ScrollRect>();
    }

    private void OnEnable()
    {
        if (defaultUser != null)
            ScrollToUser(defaultUser);
    }

    public void ScrollToUser(RectTransform userItem, bool instant = false)
    {
        if (userItem == null || scrollRect.content == null ||
            userItem == scrollRect.content ||
            !userItem.IsChildOf(scrollRect.content) ||
            !userItem.gameObject.activeInHierarchy)
            return;

        StopScroll();

        // Resolve the direct list item even if the target is nested.
        Transform listItem = userItem;

        while (listItem.parent != scrollRect.content)
            listItem = listItem.parent;

        // Leave the first entries at the current scroll position.
        if (listItem.GetSiblingIndex() < skipFirstItems)
            return;

        // Refresh dynamic layout before measuring positions.
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.content);
        Canvas.ForceUpdateCanvases();

        RectTransform viewport = scrollRect.viewport != null
            ? scrollRect.viewport
            : (RectTransform)scrollRect.transform;

        Bounds contentBounds = GetBounds(scrollRect.content, viewport);
        Bounds userBounds = GetBounds(userItem, viewport);

        Vector2 current = scrollRect.normalizedPosition;
        Vector2 target = current;

        float hiddenWidth = contentBounds.size.x - viewport.rect.width;
        float hiddenHeight = contentBounds.size.y - viewport.rect.height;

        if (scrollRect.horizontal && hiddenWidth > 0.001f)
        {
            float offset = userBounds.center.x - viewport.rect.center.x;
            target.x = Mathf.Clamp01(current.x + offset / hiddenWidth);
        }

        if (scrollRect.vertical && hiddenHeight > 0.001f)
        {
            float offset = userBounds.center.y - viewport.rect.center.y;
            target.y = Mathf.Clamp01(current.y + offset / hiddenHeight);
        }

        if (instant || duration <= 0f)
        {
            SetPosition(target);
            return;
        }

        scrollTween = DOTween.To(
                () => scrollRect.normalizedPosition,
                SetPosition,
                target,
                duration)
            .SetEase(ease)
            .SetUpdate(true);
    }

    public T AddData<T>(Transform content, T prefab)
    where T : Component
    {
        T item = Instantiate(prefab, content, false);

        item.transform.SetAsLastSibling();
        item.gameObject.SetActive(true);

        return item;
    }

    private void SetPosition(Vector2 position)
    {
        if (scrollRect.horizontal)
            scrollRect.horizontalNormalizedPosition = position.x;

        if (scrollRect.vertical)
            scrollRect.verticalNormalizedPosition = position.y;
    }

    private static Bounds GetBounds(RectTransform item, RectTransform viewport)
    {
        Vector3[] corners = new Vector3[4];
        item.GetWorldCorners(corners);

        Bounds bounds = new Bounds(
            viewport.InverseTransformPoint(corners[0]), Vector3.zero);

        for (int i = 1; i < corners.Length; i++)
            bounds.Encapsulate(viewport.InverseTransformPoint(corners[i]));

        return bounds;
    }

    public void StopScroll()
    {
        scrollTween?.Kill();
        scrollTween = null;

        if (scrollRect != null)
            scrollRect.StopMovement();
    }

    public void ClearData()
    {
        Transform content = scrollRect.content;

        for (int i = content.childCount - 1; i >= 3; i--)
        {
            Destroy(content.GetChild(i).gameObject);
        }
    }

    private void OnDisable()
    {
        StopScroll();
    }
}
