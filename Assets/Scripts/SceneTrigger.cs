using UnityEngine;

public class SceneTrigger : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string sceneToLoad; // Nombre de la escena a cargar
    // O usa esto si prefieres usar índices:
    // [SerializeField] private int sceneIndexToLoad;

    [Header("Trigger Settings")]
    [SerializeField] private string playerTag = "Player"; // Tag del jugador

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Verificar si el objeto que entró es el jugador
        if (other.CompareTag(playerTag))
        {
            // Llamar al SceneTransitionManager para cambiar de escena
            if (SceneTransitionManager.Instance != null)
            {
                SceneTransitionManager.Instance.TransitionToScene(sceneToLoad);
                // O si usas índices:
                // SceneTransitionManager.Instance.TransitionToScene(sceneIndexToLoad);
            }
            else
            {
                Debug.LogError("SceneTransitionManager no encontrado en la escena!");
            }
        }
    }

    // Visualizar el trigger en el editor
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
        
        if (boxCollider != null)
        {
            Gizmos.DrawWireCube(transform.position, boxCollider.size);
        }
    }
}
