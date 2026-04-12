using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem; // Nuevo Input System

public class Lever : MonoBehaviour
{
    [Header("Lever Settings")]
    [SerializeField] private int leverIndex; // Índice de esta palanca (0, 1, 2)
    [SerializeField] private bool isDown = false; // Estado actual

    [Header("Sprites")]
    [SerializeField] private SpriteRenderer leverSpriteRenderer;
    [SerializeField] private Sprite leverUpSprite; // Sprite palanca arriba
    [SerializeField] private Sprite leverDownSprite; // Sprite palanca abajo

    [Header("Interaction Icon")]
    [SerializeField] private GameObject interactionIcon; // Icono de "E" o similar
    [SerializeField] private float iconOffset = 1f; // Altura del icono sobre la palanca

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip leverPullSound; // Sonido al bajar palanca
    [SerializeField] private AudioClip leverResetSound; // Sonido al resetear

    [Header("Interaction Settings")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private float interactionRange = 2f;

    private bool playerInRange = false;
    private bool canInteract = true;
    private LeverPuzzleManager puzzleManager;

    // Eventos
    public UnityEvent<int> OnLeverActivated;

    private void Start()
    {
        // Buscar el puzzle manager
        puzzleManager = FindObjectOfType<LeverPuzzleManager>();

        if (puzzleManager == null)
        {
            Debug.LogError("LeverPuzzleManager no encontrado en la escena!");
        }

        // Configurar sprite inicial
        UpdateSprite();

        // Ocultar icono de interacción
        if (interactionIcon != null)
        {
            interactionIcon.SetActive(false);
        }

        // Configurar Audio Source si no existe
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        // IMPORTANTE: Configurar para que NO reproduzca al inicio
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.Stop(); // Asegurar que esté detenido
    }

    private void Update()
    {
        // Verificar si el jugador está cerca
        CheckPlayerDistance();

        // Mostrar/ocultar icono de interacción
        if (interactionIcon != null)
        {
            interactionIcon.SetActive(playerInRange && canInteract && !isDown);
        }

        // Detectar input de interacción con el nuevo Input System
        if (playerInRange && canInteract && !isDown)
        {
            // Verifica si el teclado está disponible
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                ActivateLever();
            }
        }
    }

    private void CheckPlayerDistance()
    {
        GameObject player = GameObject.FindGameObjectWithTag(playerTag);
        
        if (player != null)
        {
            float distance = Vector2.Distance(transform.position, player.transform.position);
            playerInRange = distance <= interactionRange;
        }
        else
        {
            playerInRange = false;
        }
    }

    private void ActivateLever()
    {
        if (!canInteract || isDown) return;

        // Bajar palanca
        isDown = true;
        UpdateSprite();

        // Reproducir sonido
        if (audioSource != null && leverPullSound != null)
        {
            audioSource.PlayOneShot(leverPullSound);
        }

        // Notificar al puzzle manager
        if (puzzleManager != null)
        {
            puzzleManager.OnLeverPulled(leverIndex);
        }

        // Invocar evento
        OnLeverActivated?.Invoke(leverIndex);

        // Ocultar icono
        if (interactionIcon != null)
        {
            interactionIcon.SetActive(false);
        }
    }

    /// <summary>
    /// Resetear la palanca a su estado inicial
    /// </summary>
    public void ResetLever()
    {
        isDown = false;
        UpdateSprite();

        // Reproducir sonido de reset
        if (audioSource != null && leverResetSound != null)
        {
            audioSource.PlayOneShot(leverResetSound);
        }
    }

    /// <summary>
    /// Activar/desactivar la capacidad de interactuar
    /// </summary>
    public void SetCanInteract(bool value)
    {
        canInteract = value;
        
        if (interactionIcon != null && !value)
        {
            interactionIcon.SetActive(false);
        }
    }

    private void UpdateSprite()
    {
        if (leverSpriteRenderer != null)
        {
            leverSpriteRenderer.sprite = isDown ? leverDownSprite : leverUpSprite;
        }
    }

    public bool IsDown()
    {
        return isDown;
    }

    public int GetIndex()
    {
        return leverIndex;
    }

    // Visualizar el rango de interacción en el editor
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
}