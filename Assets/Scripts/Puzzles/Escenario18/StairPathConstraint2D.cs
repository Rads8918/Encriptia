using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(1000)]
[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public class StairPathConstraint2D : MonoBehaviour
{
    [Header("Path")]
    [SerializeField] private Transform pathRoot;
    [SerializeField] private bool autoCollectPointsFromRoot = true;
    [SerializeField] private Transform[] pathPoints;
    [SerializeField, Range(0f, 1f)] private float snapStrength = 1f;
    [SerializeField] private bool keepZPosition = true;

    [Header("Optional Built-in Local Keyboard Movement")]
    [SerializeField] private bool useBuiltInKeyboardMovement = true;
    [SerializeField] private bool autoConfigureKeysByObjectName = true;
    [SerializeField] private Key upKey = Key.W;
    [SerializeField] private Key downKey = Key.S;
    [SerializeField] private Key leftKey = Key.A;
    [SerializeField] private Key rightKey = Key.D;
    [SerializeField, Min(0.01f)] private float moveSpeed = 5f;

    private Rigidbody2D rb;
    private float initialZ;
    private Vector2 inputMovement;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        initialZ = transform.position.z;
        AutoConfigureKeys();
        RefreshPathPoints();
    }

    private void OnValidate()
    {
        AutoConfigureKeys();
        RefreshPathPoints();
    }

    private void Update()
    {
        if (!useBuiltInKeyboardMovement)
        {
            inputMovement = Vector2.zero;
            return;
        }

        inputMovement = ReadKeyboardInput();
    }

    private void FixedUpdate()
    {
        if (rb == null || pathPoints == null || pathPoints.Length < 2)
        {
            return;
        }

        Vector2 currentPosition = rb.position;
        Vector2 desiredPosition = currentPosition;

        if (useBuiltInKeyboardMovement)
        {
            desiredPosition += inputMovement.normalized * moveSpeed * Time.fixedDeltaTime;
        }

        Vector2 constrainedPosition = GetClosestPointOnPath(desiredPosition);
        Vector2 finalPosition = Vector2.Lerp(currentPosition, constrainedPosition, snapStrength);

        rb.MovePosition(finalPosition);

        if (keepZPosition)
        {
            Vector3 worldPosition = transform.position;
            transform.position = new Vector3(worldPosition.x, worldPosition.y, initialZ);
        }
    }

    [ContextMenu("Refresh Path Points")]
    public void RefreshPathPoints()
    {
        if (!autoCollectPointsFromRoot || pathRoot == null)
        {
            return;
        }

        List<Transform> collectedPoints = new List<Transform>();
        CollectChildPointsRecursive(pathRoot, collectedPoints);
        pathPoints = collectedPoints.ToArray();
    }

    private void CollectChildPointsRecursive(Transform parent, List<Transform> collectedPoints)
    {
        if (parent == null)
        {
            return;
        }

        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            if (child != null)
            {
                collectedPoints.Add(child);
                CollectChildPointsRecursive(child, collectedPoints);
            }
        }
    }

    private Vector2 GetClosestPointOnPath(Vector2 point)
    {
        Vector2 bestPoint = point;
        float bestDistanceSqr = float.MaxValue;

        for (int i = 0; i < pathPoints.Length - 1; i++)
        {
            Transform startPoint = pathPoints[i];
            Transform endPoint = pathPoints[i + 1];
            if (startPoint == null || endPoint == null)
            {
                continue;
            }

            Vector2 a = startPoint.position;
            Vector2 b = endPoint.position;
            Vector2 closestPoint = GetClosestPointOnSegment(point, a, b);
            float distanceSqr = (point - closestPoint).sqrMagnitude;

            if (distanceSqr < bestDistanceSqr)
            {
                bestDistanceSqr = distanceSqr;
                bestPoint = closestPoint;
            }
        }

        return bestPoint;
    }

    private static Vector2 GetClosestPointOnSegment(Vector2 point, Vector2 a, Vector2 b)
    {
        Vector2 segment = b - a;
        float lengthSqr = segment.sqrMagnitude;
        if (lengthSqr <= Mathf.Epsilon)
        {
            return a;
        }

        float t = Mathf.Clamp01(Vector2.Dot(point - a, segment) / lengthSqr);
        return a + segment * t;
    }

    private void OnDrawGizmosSelected()
    {
        RefreshPathPoints();

        if (pathPoints == null || pathPoints.Length < 2)
        {
            return;
        }

        Gizmos.color = Color.cyan;
        for (int i = 0; i < pathPoints.Length - 1; i++)
        {
            Transform startPoint = pathPoints[i];
            Transform endPoint = pathPoints[i + 1];
            if (startPoint == null || endPoint == null)
            {
                continue;
            }

            Gizmos.DrawLine(startPoint.position, endPoint.position);
            Gizmos.DrawSphere(startPoint.position, 0.08f);
        }

        Transform lastPoint = pathPoints[pathPoints.Length - 1];
        if (lastPoint != null)
        {
            Gizmos.DrawSphere(lastPoint.position, 0.08f);
        }
    }

    private Vector2 ReadKeyboardInput()
    {
        Vector2 movement = Vector2.zero;
        if (Keyboard.current == null)
        {
            return movement;
        }

        if (Keyboard.current[upKey].isPressed)
        {
            movement.y += 1f;
        }

        if (Keyboard.current[downKey].isPressed)
        {
            movement.y -= 1f;
        }

        if (Keyboard.current[rightKey].isPressed)
        {
            movement.x += 1f;
        }

        if (Keyboard.current[leftKey].isPressed)
        {
            movement.x -= 1f;
        }

        return movement;
    }

    private void AutoConfigureKeys()
    {
        if (!autoConfigureKeysByObjectName)
        {
            return;
        }

        string objectName = gameObject.name.ToLowerInvariant();
        bool isPlayerTwo = objectName.Contains("player2") || objectName.Contains("player 2");

        if (isPlayerTwo)
        {
            upKey = Key.UpArrow;
            downKey = Key.DownArrow;
            leftKey = Key.LeftArrow;
            rightKey = Key.RightArrow;
            return;
        }

        upKey = Key.W;
        downKey = Key.S;
        leftKey = Key.A;
        rightKey = Key.D;
    }
}
