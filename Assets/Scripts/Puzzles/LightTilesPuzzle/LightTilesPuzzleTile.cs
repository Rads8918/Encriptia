using UnityEngine;
using System.Collections.Generic;

[DisallowMultipleComponent]
public class LightTilesPuzzleTile : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private LightTilesPuzzleManager puzzleManager;
    [SerializeField] private bool isCorrectTile = true;
    [SerializeField] private SpriteRenderer tileRenderer;
    [SerializeField] private SpriteRenderer[] tileRenderers;
    [SerializeField] private bool autoCollectChildRenderers = true;
    [SerializeField] private string playerTag = "Player";

    [Header("Colors")]
    [SerializeField] private Color correctColor = new Color(0.2f, 0.9f, 0.2f, 1f);
    [SerializeField] private Color incorrectColor = new Color(0.95f, 0.2f, 0.2f, 1f);
    [SerializeField] private bool showTouchedColor = false;
    [SerializeField] private Color touchedColor = new Color(0.95f, 0.85f, 0.25f, 1f);

    private bool consumedThisRound;
    private bool showingHint;
    private Color[] baseColors = new Color[0];
    private readonly HashSet<int> playersInside = new HashSet<int>();

    public bool IsCorrectTile => isCorrectTile;
    public bool HasAnyPlayerInside() => playersInside.Count > 0;

    private void Awake()
    {
        RefreshRenderers();
        CacheBaseColors();
    }

    private void Reset()
    {
        if (puzzleManager == null)
        {
            puzzleManager = GetComponentInParent<LightTilesPuzzleManager>();
        }

        if (tileRenderer == null)
        {
            tileRenderer = GetComponent<SpriteRenderer>();
        }

        if (tileRenderers == null || tileRenderers.Length == 0)
        {
            if (tileRenderer != null)
            {
                tileRenderers = new[] { tileRenderer };
            }
            else if (autoCollectChildRenderers)
            {
                tileRenderers = GetComponentsInChildren<SpriteRenderer>(true);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag))
        {
            return;
        }

        playersInside.Add(GetPlayerIdentity(other));

        if (puzzleManager == null)
        {
            puzzleManager = GetComponentInParent<LightTilesPuzzleManager>();
        }

        puzzleManager?.RegisterTileTouch(this, other);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag))
        {
            return;
        }

        playersInside.Remove(GetPlayerIdentity(other));
    }

    public void BindManager(LightTilesPuzzleManager manager)
    {
        puzzleManager = manager;
    }

    public void ResetForNewRound()
    {
        consumedThisRound = false;
        HideHint();
    }

    public bool RegisterTouch(bool allowRetouchSameTile)
    {
        if (!allowRetouchSameTile && consumedThisRound)
        {
            return false;
        }

        consumedThisRound = true;

        if (showTouchedColor && !showingHint)
        {
            SetAllColors(touchedColor);
        }

        return true;
    }

    public void ShowHint()
    {
        showingHint = true;
        SetAllColors(isCorrectTile ? correctColor : incorrectColor);
    }

    public void HideHint()
    {
        showingHint = false;
        RestoreBaseColors();
    }

    private void RefreshRenderers()
    {
        if (tileRenderers != null && tileRenderers.Length > 0)
        {
            return;
        }

        if (tileRenderer == null)
        {
            tileRenderer = GetComponent<SpriteRenderer>();
        }

        if (tileRenderer != null)
        {
            tileRenderers = new[] { tileRenderer };
            return;
        }

        if (autoCollectChildRenderers)
        {
            tileRenderers = GetComponentsInChildren<SpriteRenderer>(true);
        }
    }

    private void CacheBaseColors()
    {
        if (tileRenderers == null)
        {
            baseColors = new Color[0];
            return;
        }

        baseColors = new Color[tileRenderers.Length];
        for (int i = 0; i < tileRenderers.Length; i++)
        {
            SpriteRenderer renderer = tileRenderers[i];
            baseColors[i] = renderer != null ? renderer.color : Color.white;
        }
    }

    private void SetAllColors(Color color)
    {
        if (tileRenderers == null || tileRenderers.Length == 0)
        {
            return;
        }

        for (int i = 0; i < tileRenderers.Length; i++)
        {
            SpriteRenderer renderer = tileRenderers[i];
            if (renderer != null)
            {
                renderer.color = color;
            }
        }
    }

    private void RestoreBaseColors()
    {
        if (tileRenderers == null || tileRenderers.Length == 0)
        {
            return;
        }

        for (int i = 0; i < tileRenderers.Length; i++)
        {
            SpriteRenderer renderer = tileRenderers[i];
            if (renderer != null)
            {
                Color targetColor = (i < baseColors.Length) ? baseColors[i] : Color.white;
                renderer.color = targetColor;
            }
        }
    }

    private int GetPlayerIdentity(Collider2D collider)
    {
        if (collider.attachedRigidbody != null)
        {
            return collider.attachedRigidbody.gameObject.GetInstanceID();
        }

        return collider.transform.root.gameObject.GetInstanceID();
    }
}
