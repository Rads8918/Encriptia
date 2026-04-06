using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LightBeam : MonoBehaviour
{
    [Header("Configuración del Rayo")]
    public int maxBounces = 10;
    public float maxDistance = 50f;
    public LayerMask reflectorLayer;
    public LayerMask targetLayer;
    public LayerMask obstacleLayer;

    [Header("Visual")]
    public Color beamColor = Color.yellow;
    public float beamWidth = 0.05f;

    private LineRenderer lr;

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        lr.startWidth = beamWidth;
        lr.endWidth = beamWidth;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = beamColor;
        lr.endColor = beamColor;
        lr.useWorldSpace = true;
    }

    void Update()
    {
        CastBeam();
    }

    void CastBeam()
    {
        List<Vector3> points = new List<Vector3>();
        Vector2 origin = transform.position;
        Vector2 direction = transform.right; // apunta según rotación del objeto

        points.Add(origin);

        // Desactivar todos los targets antes de recalcular
        LightTarget.DeactivateAll();

        for (int i = 0; i < maxBounces; i++)
        {
            // Combinamos todas las capas que pueden detener el rayo
            LayerMask hitMask = reflectorLayer | targetLayer | obstacleLayer;
            RaycastHit2D hit = Physics2D.Raycast(origin + direction * 0.01f, direction, maxDistance, hitMask);

            if (!hit)
            {
                // El rayo no chocó con nada, termina en el infinito
                points.Add(origin + direction * maxDistance);
                break;
            }

            points.Add(hit.point);

            // ¿Golpeó un target?
            LightTarget target = hit.collider.GetComponent<LightTarget>();
            if (target != null)
            {
                target.Activate();
                break;
            }

            // ¿Golpeó un espejo/reflector?
            Reflector reflector = hit.collider.GetComponent<Reflector>();
            if (reflector != null)
            {
                direction = reflector.Reflect(direction, hit.normal);
                origin = hit.point;
                continue;
            }

            // Chocó con obstáculo sólido, el rayo se detiene
            break;
        }

        // Aplicar puntos al LineRenderer
        lr.positionCount = points.Count;
        lr.SetPositions(points.ToArray());
    }
}