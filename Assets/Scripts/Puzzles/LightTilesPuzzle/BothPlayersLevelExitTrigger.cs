using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider2D))]
public class BothPlayersLevelExitTrigger : MonoBehaviour
{
    [Header("Transition")]
    [SerializeField] private string nextSceneName;
    [SerializeField] private bool useSceneTransitionManager = true;
    [SerializeField] private bool oneShot = true;

    [Header("Players")]
    [SerializeField, Min(1)] private int requiredPlayers = 2;
    [SerializeField] private GameObject[] players;
    [SerializeField] private bool requireAllAssignedPlayers = true;
    [SerializeField] private string playerTag = "Player";

    private readonly HashSet<int> playersInside = new HashSet<int>();
    private readonly HashSet<int> trackedPlayers = new HashSet<int>();
    private bool isTransitioning;

    private void Awake()
    {
        RefreshTrackedPlayers();
    }

    private void OnEnable()
    {
        RefreshTrackedPlayers();
    }

    private void OnDisable()
    {
        playersInside.Clear();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isTransitioning || !IsValidPlayerCollider(other))
        {
            return;
        }

        playersInside.Add(GetPlayerIdentity(other));
        TryTransition();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (isTransitioning || !IsValidPlayerCollider(other))
        {
            return;
        }

        playersInside.Add(GetPlayerIdentity(other));
        TryTransition();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!IsValidPlayerCollider(other))
        {
            return;
        }

        playersInside.Remove(GetPlayerIdentity(other));
    }

    private int GetPlayerIdentity(Collider2D collider)
    {
        if (collider.attachedRigidbody != null)
        {
            return collider.attachedRigidbody.gameObject.GetInstanceID();
        }

        return collider.transform.root.gameObject.GetInstanceID();
    }

    private void TryTransition()
    {
        if (!HasEnoughPlayersInside())
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(nextSceneName))
        {
            Debug.LogWarning("BothPlayersLevelExitTrigger: nextSceneName esta vacio.");
            return;
        }

        isTransitioning = oneShot;

        if (useSceneTransitionManager && SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.TransitionToScene(nextSceneName);
            return;
        }

        SceneManager.LoadScene(nextSceneName);
    }

    private bool IsValidPlayerCollider(Collider2D other)
    {
        if (other == null)
        {
            return false;
        }

        int id = GetPlayerIdentity(other);
        if (trackedPlayers.Count > 0)
        {
            return trackedPlayers.Contains(id);
        }

        return other.CompareTag(playerTag);
    }

    private bool HasEnoughPlayersInside()
    {
        if (trackedPlayers.Count > 0 && requireAllAssignedPlayers)
        {
            return playersInside.Count >= trackedPlayers.Count;
        }

        int target = trackedPlayers.Count > 0 ? Mathf.Min(requiredPlayers, trackedPlayers.Count) : requiredPlayers;
        return playersInside.Count >= target;
    }

    private void RefreshTrackedPlayers()
    {
        trackedPlayers.Clear();

        if (players != null && players.Length > 0)
        {
            for (int i = 0; i < players.Length; i++)
            {
                GameObject go = players[i];
                if (go != null)
                {
                    trackedPlayers.Add(go.GetInstanceID());
                    trackedPlayers.Add(go.transform.root.gameObject.GetInstanceID());

                    Rigidbody2D rb = go.GetComponent<Rigidbody2D>();
                    if (rb != null)
                    {
                        trackedPlayers.Add(rb.gameObject.GetInstanceID());
                    }
                }
            }
            return;
        }

        GameObject[] taggedPlayers = GameObject.FindGameObjectsWithTag(playerTag);
        for (int i = 0; i < taggedPlayers.Length; i++)
        {
            if (taggedPlayers[i] != null)
            {
                trackedPlayers.Add(taggedPlayers[i].GetInstanceID());
            }
        }
    }
}
