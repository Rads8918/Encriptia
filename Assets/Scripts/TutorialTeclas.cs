using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TutorialTeclas : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private GameObject panelTutorial; // El panel/imagen del tutorial
    [SerializeField] private float duracionTutorial = 4f; // Cuánto tiempo se muestra
    [SerializeField] private float tiempoEsperaAntesDeMostrar = 0.5f; // Espera antes de mostrar (opcional)

    [Header("Fade (Opcional)")]
    [SerializeField] private bool usarFade = true;
    [SerializeField] private float duracionFade = 0.5f;
    
    private CanvasGroup canvasGroup;

    void Start()
    {
        // Obtener o crear CanvasGroup si se usa fade
        if (usarFade && panelTutorial != null)
        {
            canvasGroup = panelTutorial.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = panelTutorial.AddComponent<CanvasGroup>();
            }
            canvasGroup.alpha = 0; // Empezar invisible
        }

        // Asegurarse que el panel esté activo
        if (panelTutorial != null)
        {
            panelTutorial.SetActive(true);
            StartCoroutine(MostrarTutorial());
        }
        else
        {
            Debug.LogError("Panel Tutorial no está asignado!");
        }
    }

    IEnumerator MostrarTutorial()
    {
        // Esperar un poco antes de mostrar (opcional)
        yield return new WaitForSeconds(tiempoEsperaAntesDeMostrar);

        if (usarFade)
        {
            // Fade in
            yield return StartCoroutine(FadeIn());
            
            // Mostrar por X segundos
            yield return new WaitForSeconds(duracionTutorial);
            
            // Fade out
            yield return StartCoroutine(FadeOut());
        }
        else
        {
            // Sin fade, solo mostrar y ocultar
            panelTutorial.SetActive(true);
            yield return new WaitForSeconds(duracionTutorial);
            panelTutorial.SetActive(false);
        }

        // Ocultar el panel al final
        panelTutorial.SetActive(false);
    }

    IEnumerator FadeIn()
    {
        float tiempo = 0;
        
        while (tiempo < duracionFade)
        {
            tiempo += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0, 1, tiempo / duracionFade);
            yield return null;
        }
        
        canvasGroup.alpha = 1;
    }

    IEnumerator FadeOut()
    {
        float tiempo = 0;
        
        while (tiempo < duracionFade)
        {
            tiempo += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1, 0, tiempo / duracionFade);
            yield return null;
        }
        
        canvasGroup.alpha = 0;
    }
}