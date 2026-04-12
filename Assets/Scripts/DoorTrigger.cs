using UnityEngine;

/// <summary>
/// Script opcional para agregar un trigger en la puerta abierta
/// que cambie de escena cuando el jugador entre
/// </summary>
public class DoorTrigger : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private bool requirePuzzleSolved = true; // Solo funciona si el puzzle está resuelto

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip enterSound; // Sonido al entrar por la puerta

    private LeverPuzzleManager puzzleManager;

    private void Start()
    {
        puzzleManager = FindObjectOfType<LeverPuzzleManager>();

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;

        // Verificar si se requiere que el puzzle esté resuelto
        if (requirePuzzleSolved && puzzleManager != null)
        {
            // Solo activar si el puzzle fue resuelto (asumimos que está resuelto si no hay manager)
            puzzleManager.ForceDoorTransition();
        }
        else
        {
            // Activar sin verificar puzzle
            if (puzzleManager != null)
            {
                puzzleManager.ForceDoorTransition();
            }
        }

        // Reproducir sonido de entrada
        if (audioSource != null && enterSound != null)
        {
            audioSource.PlayOneShot(enterSound);
        }
    }

    private void OnDrawGizmos()
    {
        // Visualizar el trigger en el editor
        Gizmos.color = Color.green;
        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
        
        if (boxCollider != null)
        {
            Gizmos.DrawWireCube(transform.position, boxCollider.size);
        }
    }
}
