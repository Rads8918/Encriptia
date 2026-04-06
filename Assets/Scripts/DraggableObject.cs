using UnityEngine;

public class DraggableObject : MonoBehaviour
{
    private bool isDragging = false;
    private Vector3 offset;
    private Camera cam;

    [Header("Configuración")]
    public bool canRotate = false;      
    public float rotateSpeed = 90f;     // grados por segundo con Q/E
    public bool snapToGrid = true;
    public float gridSize = 0.5f;

    void Start()
    {
        cam = Camera.main;
    }

    void OnMouseDown()
    {
        isDragging = true;
        offset = transform.position - GetMouseWorldPos();
    }

    void OnMouseUp()
    {
        isDragging = false;
        if (snapToGrid) SnapToGrid();
    }

    void Update()
    {
        if (isDragging)
        {
            Vector3 newPos = GetMouseWorldPos() + offset;
            // Limitar a un área de juego 
            transform.position = new Vector3(newPos.x, newPos.y, transform.position.z);
        }

        // Rotación con Q y E )
        if (canRotate && isDragging)
        {
            if (Input.GetKey(KeyCode.Q))
                transform.Rotate(0, 0, rotateSpeed * Time.deltaTime);
            if (Input.GetKey(KeyCode.E))
                transform.Rotate(0, 0, -rotateSpeed * Time.deltaTime);
        }
    }

    Vector3 GetMouseWorldPos()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = Mathf.Abs(cam.transform.position.z);
        return cam.ScreenToWorldPoint(mousePos);
    }

    void SnapToGrid()
    {
        float x = Mathf.Round(transform.position.x / gridSize) * gridSize;
        float y = Mathf.Round(transform.position.y / gridSize) * gridSize;
        transform.position = new Vector3(x, y, transform.position.z);
    }
}
