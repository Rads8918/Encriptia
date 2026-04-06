using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Goal : MonoBehaviour
{
    [Header("Configuración")]
    public string nombreEscenaDestino = "HubConEscaleras"; // La escena del hub con escaleras
    public float tiempoEsperaAntesDeCambiar = 1f; // Pequeña pausa antes de cambiar

    [Header("Efectos Opcionales")]
    public AudioClip sonidoCompletado;
    public GameObject efectoParticulas;

    private bool nivelCompletado = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !nivelCompletado)
        {
            nivelCompletado = true;
            Debug.Log("¡Nivel completado! 🎉");
            
            StartCoroutine(CompletarNivel());
        }
    }

    IEnumerator CompletarNivel()
    {
        // Efectos visuales/sonoros
        if (sonidoCompletado != null)
        {
            AudioSource.PlayClipAtPoint(sonidoCompletado, transform.position);
        }

        if (efectoParticulas != null)
        {
            Instantiate(efectoParticulas, transform.position, Quaternion.identity);
        }

        // Esperar un poco
        yield return new WaitForSeconds(tiempoEsperaAntesDeCambiar);

        // Cambiar a la escena del hub con escaleras
        SceneManager.LoadScene(nombreEscenaDestino);
    }
}