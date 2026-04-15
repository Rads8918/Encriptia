using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider2D))]
public class Escenario18DoorTrigger : MonoBehaviour
{
    [Header("Transition")]
    [SerializeField] private string nextSceneName;
    [SerializeField] private bool useSceneTransitionManager = true;
    [SerializeField] private bool oneShot = true;

    [Header("Players")]
    [SerializeField, Min(1)] private int requiredPlayers = 2;
    [SerializeField] private string playerTag = "Player";

    private readonly HashSet<int> playersInside = new HashSet<int>();
    private bool transitionTriggered;

    private void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void OnDisable()
    {
        playersInside.Clear();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsValidPlayerCollider(other) || transitionTriggered)
        {
            return;
        }

        playersInside.Add(GetPlayerIdentity(other));
        TryTriggerTransition();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!IsValidPlayerCollider(other) || transitionTriggered)
        {
            return;
        }

        playersInside.Add(GetPlayerIdentity(other));
        TryTriggerTransition();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!IsValidPlayerCollider(other))
        {
            return;
        }

        playersInside.Remove(GetPlayerIdentity(other));
    }

    private void TryTriggerTransition()
    {
        if (playersInside.Count < requiredPlayers)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(nextSceneName))
        {
            Debug.LogWarning("Escenario18DoorTrigger: nextSceneName esta vacio.");
            return;
        }

        transitionTriggered = oneShot;

        if (useSceneTransitionManager && SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.TransitionToScene(nextSceneName);
            return;
        }

        SceneManager.LoadScene(nextSceneName);
    }

    private bool IsValidPlayerCollider(Collider2D other)
    {
        return other != null && other.CompareTag(playerTag);
    }

    private int GetPlayerIdentity(Collider2D col)
    {
        if (col.attachedRigidbody != null)
        {
            return col.attachedRigidbody.gameObject.GetInstanceID();
        }

        return col.transform.root.gameObject.GetInstanceID();
    }
}
