using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance { get; private set; }

    [Header("Fade Settings")]
    [SerializeField] private CanvasGroup fadeCanvasGroup;
    [SerializeField] private float fadeDuration = 1f;

    private void Awake()
    {
        // Singleton pattern para acceder desde cualquier parte
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Cambia de escena con efecto fade
    /// </summary>
    /// <param name="sceneName">Nombre de la escena a cargar</param>
    public void TransitionToScene(string sceneName)
    {
        StartCoroutine(TransitionCoroutine(sceneName));
    }

    /// <summary>
    /// Cambia de escena con efecto fade (usando índice)
    /// </summary>
    /// <param name="sceneIndex">Índice de la escena a cargar</param>
    public void TransitionToScene(int sceneIndex)
    {
        StartCoroutine(TransitionCoroutine(sceneIndex));
    }

    private IEnumerator TransitionCoroutine(string sceneName)
    {
        // Fade out (pantalla a negro)
        yield return StartCoroutine(FadeOut());

        // Cargar la nueva escena
        SceneManager.LoadScene(sceneName);

        // Fade in (negro a transparente)
        yield return StartCoroutine(FadeIn());
    }

    private IEnumerator TransitionCoroutine(int sceneIndex)
    {
        // Fade out
        yield return StartCoroutine(FadeOut());

        // Cargar la nueva escena
        SceneManager.LoadScene(sceneIndex);

        // Fade in
        yield return StartCoroutine(FadeIn());
    }

    private IEnumerator FadeOut()
    {
        float elapsedTime = 0f;
        
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            fadeCanvasGroup.alpha = Mathf.Clamp01(elapsedTime / fadeDuration);
            yield return null;
        }

        fadeCanvasGroup.alpha = 1f;
    }

    private IEnumerator FadeIn()
    {
        float elapsedTime = 0f;
        
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            fadeCanvasGroup.alpha = 1f - Mathf.Clamp01(elapsedTime / fadeDuration);
            yield return null;
        }

        fadeCanvasGroup.alpha = 0f;
    }
}
