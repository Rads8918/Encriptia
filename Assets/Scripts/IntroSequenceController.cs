using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.InputSystem;

public class IntroSequenceController : MonoBehaviour
{
    [Header("Image Sequence Settings")]
    [SerializeField] private Sprite[] introImages; // Array de imágenes de introducción
    [SerializeField] private float displayDuration = 3f; // Tiempo que se muestra cada imagen
    [SerializeField] private float fadeDuration = 1f; // Duración del fade entre imágenes

    [Header("Scene Settings")]
    [SerializeField] private string nextSceneName = "MainMenu"; // Escena a cargar después de la intro
    [SerializeField] private bool skipWithAnyKey = true; // Permitir saltar con cualquier tecla
    [SerializeField] private bool skipWithClick = true; // Permitir saltar con click

    [Header("UI References")]
    [SerializeField] private Image displayImage; // La Image UI donde se mostrarán las imágenes
    [SerializeField] private CanvasGroup canvasGroup; // Para controlar el fade

    [Header("Audio (Opcional)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip introMusic; // Música de fondo para la intro
    [SerializeField] private AudioClip transitionSound; // Sonido al cambiar de imagen (opcional)

    private int currentImageIndex = 0;
    private bool isTransitioning = false;
    private bool sequenceComplete = false;

    private void Start()
    {
        // Validar que hay imágenes
        if (introImages == null || introImages.Length == 0)
        {
            Debug.LogError("No hay imágenes de introducción asignadas!");
            LoadNextScene();
            return;
        }

        // Validar referencias
        if (displayImage == null)
        {
            Debug.LogError("Display Image no está asignado!");
            return;
        }

        if (canvasGroup == null)
        {
            Debug.LogError("Canvas Group no está asignado!");
            return;
        }

        // Reproducir música de intro si está asignada
        if (audioSource != null && introMusic != null)
        {
            audioSource.clip = introMusic;
            audioSource.loop = true;
            audioSource.Play();
        }

        // Iniciar la secuencia
        StartCoroutine(PlayIntroSequence());
    }

    private void Update()
{
    // Permitir saltar la intro si está configurado
    if (sequenceComplete) return;

    bool shouldSkip = false;

    // Detectar cualquier tecla presionada (nuevo Input System)
    if (skipWithAnyKey && Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
    {
        shouldSkip = true;
    }

    // Detectar clicks del mouse (nuevo Input System)
    if (skipWithClick && Mouse.current != null)
    {
        if (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.rightButton.wasPressedThisFrame)
        {
            shouldSkip = true;
        }
    }

    if (shouldSkip)
    {
        SkipIntro();
    }
}

    private IEnumerator PlayIntroSequence()
    {
        // Mostrar cada imagen en secuencia
        for (int i = 0; i < introImages.Length; i++)
        {
            currentImageIndex = i;
            
            // Reproducir sonido de transición si está asignado (excepto en la primera imagen)
            if (i > 0 && audioSource != null && transitionSound != null)
            {
                audioSource.PlayOneShot(transitionSound);
            }

            // Fade in de la imagen
            yield return StartCoroutine(FadeToImage(introImages[i]));

            // Esperar el tiempo de display
            yield return new WaitForSeconds(displayDuration);

            // Fade out (excepto en la última imagen, se hará al final)
            if (i < introImages.Length - 1)
            {
                yield return StartCoroutine(FadeOut());
            }
        }

        // Fade out final
        yield return StartCoroutine(FadeOut());

        // Marcar secuencia como completa
        sequenceComplete = true;

        // Cargar la siguiente escena
        LoadNextScene();
    }

    private IEnumerator FadeToImage(Sprite image)
    {
        isTransitioning = true;

        // Cambiar la imagen
        displayImage.sprite = image;
        displayImage.SetNativeSize(); // Opcional: mantener el tamaño original

        // Fade in
        float elapsedTime = 0f;
        
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Clamp01(elapsedTime / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 1f;
        isTransitioning = false;
    }

    private IEnumerator FadeOut()
    {
        isTransitioning = true;
        float elapsedTime = 0f;
        
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = 1f - Mathf.Clamp01(elapsedTime / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        isTransitioning = false;
    }

    private void SkipIntro()
    {
        if (isTransitioning || sequenceComplete) return;

        // Detener todas las corrutinas
        StopAllCoroutines();

        sequenceComplete = true;

        // Fade out rápido y cargar escena
        StartCoroutine(QuickFadeAndLoad());
    }

    private IEnumerator QuickFadeAndLoad()
    {
        float quickFadeDuration = 0.5f;
        float elapsedTime = 0f;
        
        while (elapsedTime < quickFadeDuration)
        {
            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = 1f - Mathf.Clamp01(elapsedTime / quickFadeDuration);
            yield return null;
        }

        LoadNextScene();
    }

    private void LoadNextScene()
    {
        // Fade out del audio si existe
        if (audioSource != null && audioSource.isPlaying)
        {
            StartCoroutine(FadeOutAudio());
        }

        // Cargar la siguiente escena
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.TransitionToScene(nextSceneName);
        }
        else
        {
            // Si no existe el SceneTransitionManager, cargar directamente
            SceneManager.LoadScene(nextSceneName);
        }
    }

    private IEnumerator FadeOutAudio()
    {
        float startVolume = audioSource.volume;
        float fadeTime = 1f;
        float elapsed = 0f;

        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / fadeTime);
            yield return null;
        }

        audioSource.Stop();
        audioSource.volume = startVolume; // Restaurar volumen original
    }
}
