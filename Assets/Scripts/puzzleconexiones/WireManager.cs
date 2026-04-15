using UnityEngine;
using UnityEngine.InputSystem;

public class WireManager : MonoBehaviour
{
    public static WireManager Instance;

    private Connector selectedConnector = null;
    private LineRenderer currentLine = null;
    private Camera mainCamera;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            TrySelectConnector();
        }

        if (Mouse.current.leftButton.isPressed && currentLine != null)
        {
            Vector3 mousePos = GetMouseWorldPos();
            currentLine.SetPosition(1, mousePos);
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame && selectedConnector != null)
        {
            TryConnect();
        }
    }

    void TrySelectConnector()
    {
        Vector3 mousePos = GetMouseWorldPos();
        Collider2D hit = Physics2D.OverlapPoint(mousePos);

        if (hit != null)
        {
            Connector c = hit.GetComponent<Connector>();
            if (c != null && c.isLeft)
            {
                // Si ya estaba conectado, borramos esa conexión para reconectar
                if (c.isConnected)
                {
                    c.isConnected = false;

                    // Buscar y borrar el conector derecho que estaba conectado a este
                    foreach (Connector right in PuzzleManager.Instance.rightConnectors)
                    {
                        if (right.connectorID == c.connectorID)
                        {
                            right.isConnected = false;
                            break;
                        }
                    }

                    // Borrar el cable visual que existía
                    foreach (LineRenderer lr in FindObjectsByType<LineRenderer>(FindObjectsSortMode.None))
                    {
                        Destroy(lr.gameObject);
                    }
                }

                selectedConnector = c;
                StartDrawingWire(c);
            }
        }
    }

    void StartDrawingWire(Connector c)
    {
        GameObject lineObj = new GameObject("Wire");
        currentLine = lineObj.AddComponent<LineRenderer>();
        currentLine.startWidth = 0.15f;
        currentLine.endWidth = 0.15f;
        currentLine.positionCount = 2;
        currentLine.material = new Material(Shader.Find("Sprites/Default"));
        currentLine.startColor = c.connectorColor;
        currentLine.endColor = c.connectorColor;
        currentLine.SetPosition(0, c.transform.position);
        currentLine.SetPosition(1, c.transform.position);
        currentLine.sortingOrder = 1;
    }

    void TryConnect()
    {
        Vector3 mousePos = GetMouseWorldPos();
        Collider2D hit = Physics2D.OverlapPoint(mousePos);

        if (hit != null)
        {
            Connector c = hit.GetComponent<Connector>();

            if (c != null && !c.isLeft && !c.isConnected &&
                c.connectorID == selectedConnector.connectorID)
            {
                currentLine.SetPosition(1, c.transform.position);
                selectedConnector.isConnected = true;
                c.isConnected = true;
                currentLine = null;
                selectedConnector = null;
                Debug.Log("¡Conexión correcta!");
                return;
            }
        }

        Destroy(currentLine.gameObject);
        currentLine = null;
        selectedConnector = null;
        Debug.Log("Conexión incorrecta, intenta de nuevo");
    }

    Vector3 GetMouseWorldPos()
    {
        Vector3 pos = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        pos.z = 0;
        return pos;
    }
}