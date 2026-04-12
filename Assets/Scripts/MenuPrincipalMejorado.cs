using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuPrincipalMejorado : MonoBehaviour
{
    [Header("Referencias del Personaje")]
    public GameObject personaje; // Tu personaje en la escena
    public Transform puntoFinalTemplo; // Punto donde el personaje entra al templo

    [Header("Configuraci�n de Animaci�n")]
    public float velocidadCaminata = 2f;
    public float tiempoEsperaAntesDeCarga = 1f;

    [Header("UI")]
    public GameObject panelBotones; // Panel con los botones
    public GameObject panelCreditos;
    public CanvasGroup canvasGroup; // Para fade out

    [Header("Elementos del Men� a Ocultar")]
    public GameObject tituloJuego; // Sprite del t�tulo
    public GameObject[] cartelesMenu; // Carteles de madera (Jugar, Cr�ditos, Salir)
    public float duracionFadeElementos = 1f;

    [Header("Audio (Opcional)")]
    public AudioSource audioFondo;
    public AudioClip sonidoPasos;

    private bool enTransicion = false;

    void Start()
    {
        // Asegurarse que el personaje est� en posici�n inicial
        if (personaje != null)
        {
            personaje.SetActive(true);
        }
    }

    public void Jugar()
    {
        if (!enTransicion)
        {
            StartCoroutine(AnimacionEntrarAlTemplo());
        }
    }

    IEnumerator AnimacionEntrarAlTemplo()
    {
        enTransicion = true;

        // NUEVO: Fade out del t�tulo y carteles
        if (tituloJuego != null || (cartelesMenu != null && cartelesMenu.Length > 0))
        {
            StartCoroutine(FadeOutElementosMenu());
        }

        // Ocultar botones con fade (si usas UI tradicional)
        if (panelBotones != null)
        {
            StartCoroutine(FadeOutUI(panelBotones));
        }

        // Peque�a pausa para que se note el fade
        yield return new WaitForSeconds(0.3f);

        // Activar animaci�n de caminar en el personaje si tiene Animator
        Animator animator = personaje.GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetBool("Caminando", true);
        }

        // Reproducir sonido de pasos si existe
        if (audioFondo != null && sonidoPasos != null)
        {
            audioFondo.clip = sonidoPasos;
            audioFondo.loop = true;
            audioFondo.Play();
        }

        // Mover el personaje hacia el templo
        Vector3 posicionInicial = personaje.transform.position;
        Vector3 posicionFinal = puntoFinalTemplo.position;
        float tiempoTranscurrido = 0;
        float duracion = Vector3.Distance(posicionInicial, posicionFinal) / velocidadCaminata;

        while (tiempoTranscurrido < duracion)
        {
            personaje.transform.position = Vector3.Lerp(posicionInicial, posicionFinal, tiempoTranscurrido / duracion);

            // NUEVO: Fade out del personaje al acercarse a la entrada (�ltimo 30% del camino)
            float progreso = tiempoTranscurrido / duracion;
            if (progreso > 0.7f) // Empieza a desvanecerse en el �ltimo 30%
            {
                SpriteRenderer spritePersonaje = personaje.GetComponent<SpriteRenderer>();
                if (spritePersonaje != null)
                {
                    float alphaProgreso = (progreso - 0.7f) / 0.3f; // De 0 a 1 en el �ltimo 30%
                    Color color = spritePersonaje.color;
                    color.a = Mathf.Lerp(1, 0, alphaProgreso);
                    spritePersonaje.color = color;
                }
            }

            tiempoTranscurrido += Time.deltaTime;
            yield return null;
        }

        // Asegurar posici�n final
        personaje.transform.position = posicionFinal;

        // Detener animaci�n
        if (animator != null)
        {
            animator.SetBool("Caminando", false);
        }

        // Detener sonido
        if (audioFondo != null)
        {
            audioFondo.Stop();
        }

        // Fade out completo de la pantalla
        if (canvasGroup != null)
        {
            yield return StartCoroutine(FadeOutPantalla());
        }

        // Esperar un momento antes de cargar
        yield return new WaitForSeconds(tiempoEsperaAntesDeCarga);

        // Cargar la escena del juego
        SceneManager.LoadScene("IntroScene");
    }

    IEnumerator FadeOutUI(GameObject panel)
    {
        CanvasGroup group = panel.GetComponent<CanvasGroup>();
        if (group == null)
        {
            group = panel.AddComponent<CanvasGroup>();
        }

        float duracion = 1f;
        float tiempo = 0;

        while (tiempo < duracion)
        {
            group.alpha = Mathf.Lerp(1, 0, tiempo / duracion);
            tiempo += Time.deltaTime;
            yield return null;
        }

        group.alpha = 0;
        panel.SetActive(false);
    }

    IEnumerator FadeOutPantalla()
    {
        float duracion = 1.5f;
        float tiempo = 0;

        while (tiempo < duracion)
        {
            canvasGroup.alpha = Mathf.Lerp(0, 1, tiempo / duracion);
            tiempo += Time.deltaTime;
            yield return null;
        }

        canvasGroup.alpha = 1;
    }

    // NUEVO: Fade out del t�tulo y carteles de madera
    IEnumerator FadeOutElementosMenu()
    {
        float tiempo = 0;

        // Obtener SpriteRenderer del t�tulo
        SpriteRenderer spriteRendererTitulo = null;
        if (tituloJuego != null)
        {
            spriteRendererTitulo = tituloJuego.GetComponent<SpriteRenderer>();
        }

        // Obtener SpriteRenderers de los carteles
        SpriteRenderer[] spritesCarteles = new SpriteRenderer[cartelesMenu != null ? cartelesMenu.Length : 0];
        for (int i = 0; i < spritesCarteles.Length; i++)
        {
            if (cartelesMenu[i] != null)
            {
                spritesCarteles[i] = cartelesMenu[i].GetComponent<SpriteRenderer>();
            }
        }

        // Guardar colores originales
        Color colorTituloOriginal = spriteRendererTitulo != null ? spriteRendererTitulo.color : Color.white;
        Color[] coloresOriginales = new Color[spritesCarteles.Length];
        for (int i = 0; i < spritesCarteles.Length; i++)
        {
            if (spritesCarteles[i] != null)
            {
                coloresOriginales[i] = spritesCarteles[i].color;
            }
        }

        // Fade out gradual
        while (tiempo < duracionFadeElementos)
        {
            tiempo += Time.deltaTime;
            float alpha = Mathf.Lerp(1, 0, tiempo / duracionFadeElementos);

            // Aplicar alpha al t�tulo
            if (spriteRendererTitulo != null)
            {
                Color color = colorTituloOriginal;
                color.a = alpha;
                spriteRendererTitulo.color = color;
            }

            // Aplicar alpha a los carteles
            for (int i = 0; i < spritesCarteles.Length; i++)
            {
                if (spritesCarteles[i] != null)
                {
                    Color color = coloresOriginales[i];
                    color.a = alpha;
                    spritesCarteles[i].color = color;
                }
            }

            yield return null;
        }

        // Asegurar alpha final en 0 y desactivar
        if (spriteRendererTitulo != null)
        {
            Color colorFinal = colorTituloOriginal;
            colorFinal.a = 0;
            spriteRendererTitulo.color = colorFinal;
        }

        for (int i = 0; i < spritesCarteles.Length; i++)
        {
            if (spritesCarteles[i] != null)
            {
                Color colorFinal = coloresOriginales[i];
                colorFinal.a = 0;
                spritesCarteles[i].color = colorFinal;
            }
        }

        // Desactivar objetos
        if (tituloJuego != null) tituloJuego.SetActive(false);
        foreach (GameObject cartel in cartelesMenu)
        {
            if (cartel != null) cartel.SetActive(false);
        }
    }

    public void Salir()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void MostrarCreditos()
    {
        if (panelCreditos != null)
        {
            panelCreditos.SetActive(true);
        }
    }

    public void CerrarCreditos()
    {
        if (panelCreditos != null)
        {
            panelCreditos.SetActive(false);
        }
    }
}