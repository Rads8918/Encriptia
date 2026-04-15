using UnityEngine;

public class WireDrawer : MonoBehaviour
{
    private LineRenderer lineRenderer;
    private Connector startConnector;
    private bool isDragging = false;
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (isDragging)
        {
            // El cable sigue al mouse mientras arrastras
            Vector3 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0;
            lineRenderer.SetPosition(1, mousePos);
        }
    }

    public void StartWire(Connector connector)
    {
        startConnector = connector;
        isDragging = true;

        // Crear el LineRenderer en este momento
        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.startWidth = 0.1f;
        lineRenderer.endWidth = 0.1f;
        lineRenderer.positionCount = 2;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = connector.connectorColor;
        lineRenderer.endColor = connector.connectorColor;
        lineRenderer.SetPosition(0, connector.transform.position);
        lineRenderer.SetPosition(1, connector.transform.position);
    }

    public void EndWire(Connector endConnector)
    {
        isDragging = false;

        // Verificar si la conexión es correcta
        if (endConnector != null &&
            endConnector.connectorID == startConnector.connectorID &&
            endConnector.isLeft != startConnector.isLeft)
        {
            // Conexión correcta
            lineRenderer.SetPosition(1, endConnector.transform.position);
            startConnector.isConnected = true;
            endConnector.isConnected = true;
            Debug.Log("Conexión correcta: " + startConnector.connectorID);
        }
        else
        {
            // Conexión incorrecta, borrar el cable
            Destroy(lineRenderer);
            Debug.Log("Conexión incorrecta");
        }
    }

    public void CancelWire()
    {
        isDragging = false;
        if (lineRenderer != null)
            Destroy(lineRenderer);
    }
}
