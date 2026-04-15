using UnityEngine;
using System;
using System.Collections.Generic;

[DisallowMultipleComponent]
public class BackgroundGroupController2D : MonoBehaviour
{
    private enum BackgroundSortingOrderMode
    {
        PreserveExisting = 0,
        SequentialByHierarchy = 1,
        SortByY = 2
    }

    [Header("References")]
    [SerializeField] private Camera targetCamera;
    [SerializeField] private bool autoCollectChildRenderers = true;
    [SerializeField] private bool includeInactiveChildren = true;
    [SerializeField] private SpriteRenderer[] targetRenderers;

    [Header("Sorting")]
    [SerializeField] private string backgroundSortingLayerName = "Background";
    [SerializeField] private bool overrideSortingOrder = false;
    [SerializeField] private BackgroundSortingOrderMode sortingOrderMode = BackgroundSortingOrderMode.SequentialByHierarchy;
    [SerializeField] private int backgroundSortingOrder = -1000;
    [SerializeField] private int sortingOrderStep = 1;
    [SerializeField] private bool higherYGetsHigherOrder = true;

    [Header("Follow Camera")]
    [SerializeField] private bool followCameraY = false;
    [SerializeField] private bool keepX = true;
    [SerializeField] private float yOffset = 0f;

    private float initialX;
    private float initialZ;

    private void Awake()
    {
        initialX = transform.position.x;
        initialZ = transform.position.z;

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        RefreshRenderers();
        ApplyBackgroundSorting();
    }

    private void LateUpdate()
    {
        ApplyBackgroundSorting();

        if (followCameraY && targetCamera != null)
        {
            Vector3 currentPosition = transform.position;
            float targetX = keepX ? initialX : currentPosition.x;
            transform.position = new Vector3(targetX, targetCamera.transform.position.y + yOffset, initialZ);
        }
    }

    [ContextMenu("Refresh Renderers")]
    public void RefreshRenderers()
    {
        if (!autoCollectChildRenderers)
        {
            return;
        }

        targetRenderers = GetComponentsInChildren<SpriteRenderer>(includeInactiveChildren);
    }

    [ContextMenu("Apply Background Sorting")]
    public void ApplyBackgroundSorting()
    {
        if (targetRenderers == null || targetRenderers.Length == 0)
        {
            return;
        }

        SpriteRenderer[] orderedRenderers = GetOrderedRenderers();

        for (int i = 0; i < orderedRenderers.Length; i++)
        {
            SpriteRenderer renderer = orderedRenderers[i];
            if (renderer == null)
            {
                continue;
            }

            renderer.sortingLayerName = backgroundSortingLayerName;

            if (overrideSortingOrder)
            {
                renderer.sortingOrder = backgroundSortingOrder + (i * Mathf.Max(1, sortingOrderStep));
            }
        }
    }

    private SpriteRenderer[] GetOrderedRenderers()
    {
        if (targetRenderers == null || targetRenderers.Length == 0 || !overrideSortingOrder)
        {
            return targetRenderers;
        }

        List<SpriteRenderer> ordered = new List<SpriteRenderer>(targetRenderers.Length);
        for (int i = 0; i < targetRenderers.Length; i++)
        {
            if (targetRenderers[i] != null)
            {
                ordered.Add(targetRenderers[i]);
            }
        }

        switch (sortingOrderMode)
        {
            case BackgroundSortingOrderMode.SortByY:
                ordered.Sort(CompareByY);
                break;
            case BackgroundSortingOrderMode.SequentialByHierarchy:
                ordered.Sort(CompareByHierarchyPath);
                break;
            case BackgroundSortingOrderMode.PreserveExisting:
            default:
                ordered.Sort((a, b) => a.sortingOrder.CompareTo(b.sortingOrder));
                break;
        }

        return ordered.ToArray();
    }

    private int CompareByY(SpriteRenderer a, SpriteRenderer b)
    {
        float ay = a.transform.position.y;
        float by = b.transform.position.y;
        int compare = ay.CompareTo(by);
        return higherYGetsHigherOrder ? compare : -compare;
    }

    private int CompareByHierarchyPath(SpriteRenderer a, SpriteRenderer b)
    {
        string pathA = GetHierarchyPath(a.transform);
        string pathB = GetHierarchyPath(b.transform);
        return string.CompareOrdinal(pathA, pathB);
    }

    private static string GetHierarchyPath(Transform target)
    {
        if (target == null)
        {
            return string.Empty;
        }

        Stack<string> parts = new Stack<string>();
        Transform current = target;
        while (current != null)
        {
            parts.Push($"{current.GetSiblingIndex():D4}_{current.name}");
            current = current.parent;
        }

        return string.Join("/", parts.ToArray());
    }
}
