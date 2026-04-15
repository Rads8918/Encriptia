using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public class LightTilesPuzzleManager : MonoBehaviour
{
    [Header("Tiles")]
    [SerializeField] private LightTilesPuzzleTile[] tiles;
    [SerializeField] private bool allowRetouchSameTile = false;

    [Header("Cycle Setup")]
    [SerializeField, Min(1)] private int requiredTouches = 4;
    [SerializeField] private bool showPreviewOnRoundStart = true;
    [SerializeField, Min(0f)] private float previewDuration = 1f;
    [SerializeField] private bool startRoundOnEnable = true;

    [Header("Counter UI")]
    [SerializeField] private TMP_Text remainingTouchesText;
    [SerializeField] private string remainingTouchesFormat = "Baldosas restantes: {0}";

    [Header("Players")]
    [SerializeField] private GameObject[] players;
    [SerializeField] private List<string> movementScriptNameHints = new List<string> { "MovimientoP1", "MovimientoP2", "PlayerMovement" };

    [Header("Failure")]
    [SerializeField] private bool resetSceneOnFailure = true;

    [Header("Cycle Success")]
    [SerializeField, Min(0f)] private float unlockDelayOnSuccess = 0.75f;

    [Header("Events")]
    [SerializeField] private UnityEvent onPreviewStarted;
    [SerializeField] private UnityEvent onInputEnabled;
    [SerializeField] private UnityEvent onSuccess;
    [SerializeField] private UnityEvent onFailure;

    private readonly Dictionary<Rigidbody2D, RigidbodyConstraints2D> rbConstraintsCache = new Dictionary<Rigidbody2D, RigidbodyConstraints2D>();
    private readonly Dictionary<Behaviour, bool> behaviourStateCache = new Dictionary<Behaviour, bool>();

    private bool inputEnabled;
    private bool roundResolved;
    private int touchCount;
    private Coroutine cycleRoutine;

    private void OnEnable()
    {
        if (startRoundOnEnable)
        {
            BeginRound();
        }
    }

    private void OnDisable()
    {
        UnlockPlayers();
        inputEnabled = false;
    }

    public void BeginRound()
    {
        if (cycleRoutine != null)
        {
            StopCoroutine(cycleRoutine);
        }

        TryAutoAssignTiles();
        ResetRoundState();
        cycleRoutine = StartCoroutine(RunRound());
    }

    public void RegisterTileTouch(LightTilesPuzzleTile tile, Collider2D playerCollider)
    {
        if (!inputEnabled || roundResolved || tile == null || playerCollider == null)
        {
            return;
        }

        if (!tile.RegisterTouch(allowRetouchSameTile))
        {
            return;
        }

        touchCount++;
        UpdateRemainingCounter();

        if (touchCount >= requiredTouches)
        {
            roundResolved = true;
            StartCoroutine(ResolveRound());
        }
    }

    private IEnumerator RunRound()
    {
        BindAndResetAllTiles();

        if (showPreviewOnRoundStart)
        {
            ShowAllHints();
            onPreviewStarted?.Invoke();
            yield return new WaitForSeconds(previewDuration);
            HideAllHints();
        }

        inputEnabled = true;
        UpdateRemainingCounter();
        onInputEnabled?.Invoke();
    }

    private IEnumerator ResolveRound()
    {
        inputEnabled = false;
        LockPlayers();
        ShowAllHints();
        onPreviewStarted?.Invoke();
        yield return new WaitForSeconds(previewDuration);

        bool playerOnIncorrectTile = IsAnyPlayerStandingOnIncorrectTile();
        if (playerOnIncorrectTile)
        {
            onFailure?.Invoke();
            HideAllHints();

            if (resetSceneOnFailure)
            {
                Scene activeScene = SceneManager.GetActiveScene();
                SceneManager.LoadScene(activeScene.name);
                yield break;
            }

            UnlockPlayers();
            yield break;
        }

        onSuccess?.Invoke();
        HideAllHints();

        if (unlockDelayOnSuccess > 0f)
        {
            yield return new WaitForSeconds(unlockDelayOnSuccess);
        }

        UnlockPlayers();
        PrepareNextCycle();
    }

    private void ResetRoundState()
    {
        UnlockPlayers();
        inputEnabled = false;
        roundResolved = false;
        touchCount = 0;
        BindAndResetAllTiles();
        UpdateRemainingCounter();
    }

    private void TryAutoAssignTiles()
    {
        if (tiles != null && tiles.Length > 0)
        {
            return;
        }

        tiles = GetComponentsInChildren<LightTilesPuzzleTile>(true);
    }

    private void LockPlayers()
    {
        foreach (GameObject player in GetPlayers())
        {
            if (player == null)
            {
                continue;
            }

            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                if (!rbConstraintsCache.ContainsKey(rb))
                {
                    rbConstraintsCache.Add(rb, rb.constraints);
                }

                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
                rb.constraints = RigidbodyConstraints2D.FreezeAll;
            }

            Behaviour[] behaviours = player.GetComponents<Behaviour>();
            foreach (Behaviour behaviour in behaviours)
            {
                if (behaviour == null || behaviour == this)
                {
                    continue;
                }

                if (!HasMovementHint(behaviour.GetType().Name))
                {
                    continue;
                }

                if (!behaviourStateCache.ContainsKey(behaviour))
                {
                    behaviourStateCache.Add(behaviour, behaviour.enabled);
                }

                behaviour.enabled = false;
            }
        }
    }

    private void UnlockPlayers()
    {
        foreach (KeyValuePair<Rigidbody2D, RigidbodyConstraints2D> pair in rbConstraintsCache)
        {
            if (pair.Key == null)
            {
                continue;
            }

            pair.Key.constraints = pair.Value;
        }
        rbConstraintsCache.Clear();

        foreach (KeyValuePair<Behaviour, bool> pair in behaviourStateCache)
        {
            if (pair.Key == null)
            {
                continue;
            }

            pair.Key.enabled = pair.Value;
        }
        behaviourStateCache.Clear();
    }

    private bool HasMovementHint(string typeName)
    {
        if (string.IsNullOrWhiteSpace(typeName))
        {
            return false;
        }

        for (int i = 0; i < movementScriptNameHints.Count; i++)
        {
            string hint = movementScriptNameHints[i];
            if (string.IsNullOrWhiteSpace(hint))
            {
                continue;
            }

            if (typeName.ToLowerInvariant().Contains(hint.ToLowerInvariant()))
            {
                return true;
            }
        }

        return false;
    }

    private void PrepareNextCycle()
    {
        roundResolved = false;
        touchCount = 0;
        BindAndResetAllTiles();
        UpdateRemainingCounter();
        inputEnabled = true;
        onInputEnabled?.Invoke();
    }

    private void BindAndResetAllTiles()
    {
        foreach (LightTilesPuzzleTile tile in tiles)
        {
            if (tile == null)
            {
                continue;
            }

            tile.BindManager(this);
            tile.ResetForNewRound();
        }
    }

    private void ShowAllHints()
    {
        foreach (LightTilesPuzzleTile tile in tiles)
        {
            if (tile == null)
            {
                continue;
            }

            tile.ShowHint();
        }
    }

    private void HideAllHints()
    {
        foreach (LightTilesPuzzleTile tile in tiles)
        {
            if (tile == null)
            {
                continue;
            }

            tile.HideHint();
        }
    }

    private void UpdateRemainingCounter()
    {
        if (remainingTouchesText == null)
        {
            return;
        }

        int remaining = Mathf.Max(0, requiredTouches - touchCount);
        remainingTouchesText.text = string.Format(remainingTouchesFormat, remaining);
    }

    private bool IsAnyPlayerStandingOnIncorrectTile()
    {
        if (tiles == null || tiles.Length == 0)
        {
            return false;
        }

        for (int i = 0; i < tiles.Length; i++)
        {
            LightTilesPuzzleTile tile = tiles[i];
            if (tile == null || tile.IsCorrectTile)
            {
                continue;
            }

            if (tile.HasAnyPlayerInside())
            {
                return true;
            }
        }

        return false;
    }

    private IEnumerable<GameObject> GetPlayers()
    {
        bool hasAssignedPlayers = players != null && players.Length > 0;
        if (hasAssignedPlayers)
        {
            for (int i = 0; i < players.Length; i++)
            {
                if (players[i] != null)
                {
                    yield return players[i];
                }
            }
            yield break;
        }

        GameObject[] taggedPlayers = GameObject.FindGameObjectsWithTag("Player");
        for (int i = 0; i < taggedPlayers.Length; i++)
        {
            if (taggedPlayers[i] != null)
            {
                yield return taggedPlayers[i];
            }
        }
    }
}
