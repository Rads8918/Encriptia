using UnityEngine;

public class Reflector : MonoBehaviour
{
    [Header("Tipo de reflector")]
    public ReflectorType type = ReflectorType.Mirror;

    public enum ReflectorType
    {
        Mirror,      // refleja el rayo según el ángulo de la superficie
        Prism45,     // desvía exactamente 45°
        Prism90      // desvía exactamente 90°
    }

    public Vector2 Reflect(Vector2 incomingDir, Vector2 surfaceNormal)
    {
        switch (type)
        {
            case ReflectorType.Mirror:
                return Vector2.Reflect(incomingDir, surfaceNormal);

            case ReflectorType.Prism45:
                float angle45 = 45f * Mathf.Deg2Rad;
                return new Vector2(
                    incomingDir.x * Mathf.Cos(angle45) - incomingDir.y * Mathf.Sin(angle45),
                    incomingDir.x * Mathf.Sin(angle45) + incomingDir.y * Mathf.Cos(angle45)
                ).normalized;

            case ReflectorType.Prism90:
                // Rota 90° el vector entrante
                return new Vector2(-incomingDir.y, incomingDir.x).normalized;

            default:
                return Vector2.Reflect(incomingDir, surfaceNormal);
        }
    }
}