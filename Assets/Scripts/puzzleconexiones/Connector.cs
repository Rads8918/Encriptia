using UnityEngine;

public class Connector : MonoBehaviour
{
    public int connectorID;        // número único para identificar este conector
    public Color connectorColor;   // su color
    public bool isLeft;            // ¿está en el lado izquierdo?
    public bool isConnected;       // ¿ya fue conectado correctamente?

    private void OnValidate()
    {
        // Esto actualiza el color visual automáticamente en el editor
        GetComponentInChildren<SpriteRenderer>().color = connectorColor;
    }
}
