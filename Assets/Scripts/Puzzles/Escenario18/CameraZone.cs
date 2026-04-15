using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider2D))]
public class CameraZone : MonoBehaviour
{
    [Header("Camera Target")]
    [SerializeField] private bool useZoneTransformAsCameraTarget = true;
    [SerializeField] private Transform cameraTargetPoint;
    [SerializeField] private float targetXOffset = 0f;
    [SerializeField] private float targetYOffset = 0f;

    [Header("Filter")]
    [SerializeField] private string playerTag = "Player";

    [Header("Optional Notification")]
    [SerializeField] private CameraCoopController cameraController;

    private readonly HashSet<int> playersInside = new HashSet<int>();
    private BoxCollider2D zoneCollider;

    private void Awake()
    {
        zoneCollider = GetComponent<BoxCollider2D>();
        zoneCollider.isTrigger = true;
    }

    private void OnEnable()
    {
        NotifyController();
    }

    private void OnDisable()
    {
        playersInside.Clear();
        NotifyController();
    }

    public bool ContainsPlayer(Transform player)
    {
        if (player == null)
        {
            return false;
        }

        int playerId = player.gameObject.GetInstanceID();
        if (playersInside.Contains(playerId))
        {
            return true;
        }

        if (zoneCollider == null)
        {
            zoneCollider = GetComponent<BoxCollider2D>();
        }

        Bounds bounds = zoneCollider.bounds;
        return bounds.Contains(player.position);
    }

    public Vector2 GetTargetPosition()
    {
        Transform point = cameraTargetPoint != null
            ? cameraTargetPoint
            : (useZoneTransformAsCameraTarget ? transform : null);

        if (point == null)
        {
            return Vector2.zero;
        }

        return new Vector2(
            point.position.x + targetXOffset,
            point.position.y + targetYOffset
        );
    }

    public float GetTargetY()
    {
        return GetTargetPosition().y;
    }

    public float GetTargetX()
    {
        return GetTargetPosition().x;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsPlayerCollider(other))
        {
            return;
        }

        playersInside.Add(GetPlayerIdentity(other));
        NotifyController();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!IsPlayerCollider(other))
        {
            return;
        }

        playersInside.Remove(GetPlayerIdentity(other));
        NotifyController();
    }

    private bool IsPlayerCollider(Collider2D other)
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

    private void NotifyController()
    {
        if (cameraController != null)
        {
            cameraController.NotifyZoneStateChanged(this);
        }
    }
}
