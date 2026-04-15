using UnityEngine;
using System.Collections.Generic;

[DisallowMultipleComponent]
public class ForegroundDepthObject : MonoBehaviour
{
    private enum ScaleApplicationMode
    {
        None = 0,
        RootTransform = 1,
        ChildRenderers = 2
    }

    [Header("References")]
    [SerializeField] private bool autoCollectChildRenderers = true;
    [SerializeField] private bool includeInactiveChildren = true;
    [SerializeField] private bool requireGroupedChildren = true;
    [SerializeField] private bool autoIgnoreBackgroundNamedAncestors = true;
    [SerializeField] private string[] backgroundNameKeywords = { "background", "fondo" };
    [SerializeField] private string[] excludedSortingLayerNames = { "Background" };
    [SerializeField] private Transform[] ignoredRoots;
    [SerializeField] private SpriteRenderer[] targetRenderers;

    [Header("Depth Settings")]
    [SerializeField] private DepthLevel depthLevel = DepthLevel.FrontBottom;
    [SerializeField] private ScaleApplicationMode scaleApplicationMode = ScaleApplicationMode.None;
    [SerializeField, Min(0.01f)] private float baseScale = 1f;
    [SerializeField, Min(0f)] private float foregroundBoostScale = 0f;
    [SerializeField] private string frontSortingLayerName = "Front";
    [SerializeField] private string midSortingLayerName = "Mid";

    [Header("Sorting Order by Y")]
    [SerializeField, Min(1)] private int sortingOrderByYMultiplier = 100;
    [SerializeField] private int sortingOrderOffset = 0;

    private Vector3[] originalRendererScales;
    private Vector3 originalRootScale;
    private bool scalesCached;
    private bool rendererScalesCached;

    private void Awake()
    {
        CacheOriginalState();
        RefreshRenderers();
    }

    private void OnEnable()
    {
        CacheOriginalState();
        RefreshRenderers();
        ApplyDepth(depthLevel);
    }

    private void OnValidate()
    {
        if (autoCollectChildRenderers)
        {
            RefreshRenderers();
        }

        RestoreOriginalScales();

        if (!Application.isPlaying)
        {
            ApplySortingLayer(depthLevel);
        }
    }

    private void Start()
    {
        ApplyDepth(depthLevel);
    }

    private void OnDisable()
    {
        RestoreOriginalScales();
    }

    private void OnDestroy()
    {
        RestoreOriginalScales();
    }

    private void LateUpdate()
    {
        if (targetRenderers == null || targetRenderers.Length == 0)
        {
            return;
        }

        for (int i = 0; i < targetRenderers.Length; i++)
        {
            SpriteRenderer renderer = targetRenderers[i];
            if (renderer == null)
            {
                continue;
            }

            renderer.sortingOrder = sortingOrderOffset - Mathf.RoundToInt(renderer.transform.position.y * sortingOrderByYMultiplier);
        }
    }

    public void ApplyDepth(DepthLevel level)
    {
        depthLevel = level;
        RestoreOriginalScales();

        if (targetRenderers == null || targetRenderers.Length == 0)
        {
            return;
        }

        ApplySortingLayer(level);
    }

    [ContextMenu("Refresh Renderers")]
    public void RefreshRenderers()
    {
        if (!autoCollectChildRenderers)
        {
            return;
        }

        if (autoIgnoreBackgroundNamedAncestors && HasBackgroundNamedAncestor(transform))
        {
            targetRenderers = System.Array.Empty<SpriteRenderer>();
            originalRendererScales = System.Array.Empty<Vector3>();
            rendererScalesCached = true;
            return;
        }

        SpriteRenderer[] allRenderers = GetComponentsInChildren<SpriteRenderer>(includeInactiveChildren);
        if (requireGroupedChildren && allRenderers.Length <= 1)
        {
            targetRenderers = System.Array.Empty<SpriteRenderer>();
            originalRendererScales = System.Array.Empty<Vector3>();
            rendererScalesCached = true;
            return;
        }

        List<SpriteRenderer> filteredRenderers = new List<SpriteRenderer>(allRenderers.Length);

        for (int i = 0; i < allRenderers.Length; i++)
        {
            SpriteRenderer renderer = allRenderers[i];
            if (renderer == null || ShouldIgnoreRenderer(renderer))
            {
                continue;
            }

            filteredRenderers.Add(renderer);
        }

        targetRenderers = filteredRenderers.ToArray();
        CacheOriginalScales();
    }

    [ContextMenu("Restore Original Scales")]
    public void RestoreOriginalScales()
    {
        if (!scalesCached)
        {
            CacheOriginalState();
        }

        transform.localScale = originalRootScale;

        if (targetRenderers == null || originalRendererScales == null)
        {
            return;
        }

        int count = Mathf.Min(targetRenderers.Length, originalRendererScales.Length);
        for (int i = 0; i < count; i++)
        {
            SpriteRenderer renderer = targetRenderers[i];
            if (renderer == null)
            {
                continue;
            }

            renderer.transform.localScale = originalRendererScales[i];
        }
    }

    private void CacheOriginalScales()
    {
        if (targetRenderers == null)
        {
            originalRendererScales = null;
            rendererScalesCached = false;
            return;
        }

        if (rendererScalesCached && originalRendererScales != null && originalRendererScales.Length == targetRenderers.Length)
        {
            return;
        }

        originalRendererScales = new Vector3[targetRenderers.Length];
        for (int i = 0; i < targetRenderers.Length; i++)
        {
            SpriteRenderer renderer = targetRenderers[i];
            originalRendererScales[i] = renderer != null ? renderer.transform.localScale : Vector3.one;
        }

        rendererScalesCached = true;
    }

    [ContextMenu("Apply Recommended Defaults")]
    public void ApplyRecommendedDefaults()
    {
        scaleApplicationMode = ScaleApplicationMode.None;
        baseScale = 1f;
        foregroundBoostScale = 0f;
        frontSortingLayerName = "Front";
        midSortingLayerName = "Mid";
        RestoreOriginalScales();
        rendererScalesCached = false;
        RefreshRenderers();
        ApplyDepth(depthLevel);
    }

    private void CacheOriginalState()
    {
        if (scalesCached)
        {
            return;
        }

        originalRootScale = transform.localScale;
        scalesCached = true;
    }

    private void ApplySortingLayer(DepthLevel level)
    {
        if (targetRenderers == null || targetRenderers.Length == 0)
        {
            return;
        }

        bool isFrontLevel = level == DepthLevel.FrontBottom || level == DepthLevel.FrontTop;
        string sortingLayerName = isFrontLevel ? frontSortingLayerName : midSortingLayerName;

        for (int i = 0; i < targetRenderers.Length; i++)
        {
            SpriteRenderer renderer = targetRenderers[i];
            if (renderer == null)
            {
                continue;
            }

            renderer.sortingLayerName = sortingLayerName;
        }
    }

    private bool ShouldIgnoreRenderer(SpriteRenderer renderer)
    {
        if (renderer == null)
        {
            return true;
        }

        if (ignoredRoots != null)
        {
            for (int i = 0; i < ignoredRoots.Length; i++)
            {
                Transform ignoredRoot = ignoredRoots[i];
                if (ignoredRoot != null && renderer.transform.IsChildOf(ignoredRoot))
                {
                    return true;
                }
            }
        }

        if (excludedSortingLayerNames != null)
        {
            for (int i = 0; i < excludedSortingLayerNames.Length; i++)
            {
                string excludedLayer = excludedSortingLayerNames[i];
                if (!string.IsNullOrWhiteSpace(excludedLayer) && renderer.sortingLayerName == excludedLayer)
                {
                    return true;
                }
            }
        }

        if (autoIgnoreBackgroundNamedAncestors && HasBackgroundNamedAncestor(renderer.transform))
        {
            return true;
        }

        return false;
    }

    private bool HasBackgroundNamedAncestor(Transform target)
    {
        if (target == null || backgroundNameKeywords == null || backgroundNameKeywords.Length == 0)
        {
            return false;
        }

        Transform current = target;
        while (current != null)
        {
            string currentName = current.name.ToLowerInvariant();
            for (int i = 0; i < backgroundNameKeywords.Length; i++)
            {
                string keyword = backgroundNameKeywords[i];
                if (!string.IsNullOrWhiteSpace(keyword) && currentName.Contains(keyword.ToLowerInvariant()))
                {
                    return true;
                }
            }

            current = current.parent;
        }

        return false;
    }
}
