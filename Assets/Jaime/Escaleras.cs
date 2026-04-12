using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Escaleras : MonoBehaviour
{
    [Header("Configuración")]
    public string nombreSiguienteEscena = "Nivel2"; // La siguiente escena
    public KeyCode teclaInteraccion = KeyCode.E;
    
    [Header("UI (Opcional)")]
    public GameObject indicadorPresionarE; // Sprite o UI que diga "Presiona E"
    
    [Header("Efectos Opcionales")]
    public AudioClip sonidoSubir;

    private bool jugadorCerca = false;

    void Start()
    {
        // Ocultar el indicador al inicio
        if (indicadorPresionarE != null)
        {
            indicadorPresionarE.SetActive(false);
        }
    }

    void Update()
    {
        // Si el jugador está cerca y presiona E
        if (jugadorCerca && Keyboard.current.eKey.wasPressedThisFrame)
        {
            SubirEscaleras();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = true;
            
            // Mostrar indicador de "Presiona E"
            if (indicadorPresionarE != null)
            {
                indicadorPresionarE.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = false;
            
            // Ocultar indicador
            if (indicadorPresionarE != null)
            {
                indicadorPresionarE.SetActive(false);
            }
        }
    }

    void SubirEscaleras()
    {
        // Sonido
        if (sonidoSubir != null)
        {
            AudioSource.PlayClipAtPoint(sonidoSubir, transform.position);
        }

        // Cambiar de escena
        SceneManager.LoadScene(nombreSiguienteEscena);
    }
}
