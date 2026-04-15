using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class PlayerDepthController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer targetRenderer;

    [Header("Transition")]
    [SerializeField, Min(0.01f)] private float scaleLerpDuration = 0.3f;
    [SerializeField] private bool useInitialScaleAsFrontBase = true;

    [Header("Layer Scale Multipliers")]
    [SerializeField, Min(0.01f)] private float frontBottomScale = 1f;
    [SerializeField, Min(0.01f)] private float midScale = 0.65f;
    [SerializeField, Min(0.01f)] private float frontTopScale = 1f;
    [SerializeField, Min(0f)] private float foregroundBoostScale = 0f;

    [Header("Sorting Layers")]
    [SerializeField] private string frontSortingLayerName = "Front";
    [SerializeField] private string midSortingLayerName = "Mid";

    [Header("Sorting Order by Y")]
    [SerializeField, Min(1)] private int sortingOrderByYMultiplier = 100;
    [SerializeField] private int frontBottomOrderOffset = 0;
    [SerializeField] private int midOrderOffset = 1000;
    [SerializeField] private int frontTopOrderOffset = 2000;

    public DepthLevel CurrentDepth { get; private set; } = DepthLevel.FrontBottom;

    private Coroutine scaleCoroutine;
    private Vector3 activeScale;
    private int activeSortingOffset;
    private Vector3 initialLocalScale;

    private void Awake()
    {
        if (targetRenderer == null)
        {
            targetRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        initialLocalScale = transform.localScale;
        ResolveVisuals(CurrentDepth, out activeScale, out string sortingLayer, out activeSortingOffset);
        transform.localScale = activeScale;
        ApplySortingLayer(sortingLayer);
        UpdateSortingOrder();
    }

    private void LateUpdate()
    {
        UpdateSortingOrder();
    }

    public void SetDepth(DepthLevel level)
    {
        SetDepth(level, -1f, string.Empty);
    }

    public void SetDepth(DepthLevel level, float overrideScale, string overrideSortingLayerName)
    {
        CurrentDepth = level;

        ResolveVisuals(level, out Vector3 resolvedScale, out string resolvedSortingLayer, out int resolvedOffset);

        activeScale = overrideScale > 0f ? Vector3.one * overrideScale : resolvedScale;
        activeSortingOffset = resolvedOffset;

        if (!string.IsNullOrWhiteSpace(overrideSortingLayerName))
        {
            resolvedSortingLayer = overrideSortingLayerName;
        }

        ApplySortingLayer(resolvedSortingLayer);

        if (scaleCoroutine != null)
        {
            StopCoroutine(scaleCoroutine);
        }

        scaleCoroutine = StartCoroutine(LerpScaleRoutine(activeScale));
        UpdateSortingOrder();
    }

    private void ResolveVisuals(DepthLevel level, out Vector3 targetScale, out string sortingLayerName, out int sortingOffset)
    {
        float scaleMultiplier;
        switch (level)
        {
            case DepthLevel.Mid:
                scaleMultiplier = midScale;
                sortingLayerName = midSortingLayerName;
                sortingOffset = midOrderOffset;
                break;
            case DepthLevel.FrontTop:
                scaleMultiplier = frontTopScale + foregroundBoostScale;
                sortingLayerName = frontSortingLayerName;
                sortingOffset = frontTopOrderOffset;
                break;
            default:
                scaleMultiplier = frontBottomScale + foregroundBoostScale;
                sortingLayerName = frontSortingLayerName;
                sortingOffset = frontBottomOrderOffset;
                break;
        }

        targetScale = useInitialScaleAsFrontBase
            ? Vector3.Scale(initialLocalScale, Vector3.one * scaleMultiplier)
            : Vector3.one * scaleMultiplier;
    }

    private IEnumerator LerpScaleRoutine(Vector3 targetScale)
    {
        Vector3 start = transform.localScale;
        Vector3 end = targetScale;
        float elapsed = 0f;

        while (elapsed < scaleLerpDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / scaleLerpDuration);
            transform.localScale = Vector3.Lerp(start, end, t);
            yield return null;
        }

        transform.localScale = end;
        scaleCoroutine = null;
    }

    private void ApplySortingLayer(string sortingLayerName)
    {
        if (targetRenderer == null || string.IsNullOrWhiteSpace(sortingLayerName))
        {
            return;
        }

        targetRenderer.sortingLayerName = sortingLayerName;
    }

    private void UpdateSortingOrder()
    {
        if (targetRenderer == null)
        {
            return;
        }

        int yOrder = -Mathf.RoundToInt(transform.position.y * sortingOrderByYMultiplier);
        targetRenderer.sortingOrder = activeSortingOffset + yOrder;
    }
}
