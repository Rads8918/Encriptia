using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro; // Si usas TextMeshPro

public class IntroSequenceControllerAdvanced : MonoBehaviour
{
    [Header("Image Sequence Settings")]
    [SerializeField] private Sprite[] introImages;
    [SerializeField] private float displayDuration = 3f;
    [SerializeField] private float fadeDuration = 1f;

    [Header("Scene Settings")]
    [SerializeField] private string nextSceneName = "MainMenu";
    [SerializeField] private bool skipWithAnyKey = true;
    [SerializeField] private bool skipWithClick = true;

    [Header("UI References")]
    [SerializeField] private Image displayImage;
    [SerializeField] private CanvasGroup imageCanvasGroup;

    [Header("Skip Button (Opcional)")]
    [SerializeField] private Button skipButton; // Botón de Skip visible
    [SerializeField] private CanvasGroup skipButtonCanvasGroup; // Para hacer fade del botón
    [SerializeField] private float skipButtonFadeDelay = 1f; // Tiempo antes de mostrar el botón

    [Header("Progress Indicator (Opcional)")]
    [SerializeField] private GameObject progressDotsPrefab; // Prefab de un punto
    [SerializeField] private Transform progressDotsContainer; // Container para los puntos
    [SerializeField] private Color activeColor = Color.white;
    [SerializeField] private Color inactiveColor = new Color(1f, 1f, 1f, 0.3f);
    
    [Header("Text Display (Opcional)")]
    [SerializeField] private TextMeshProUGUI displayText; // Para mostrar texto junto a las imágenes
    [SerializeField] private string[] imageTexts; // Textos correspondientes a cada imagen
    [SerializeField] private CanvasGroup textCanvasGroup;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip introMusic;
    [SerializeField] private AudioClip transitionSound;

    private int currentImageIndex = 0;
    private bool isTransitioning = false;
    private bool sequenceComplete = false;
    private Image[] progressDots;

    private void Start()
    {
        if (introImages == null || introImages.Length == 0)
        {
            Debug.LogError("No hay imágenes de introducción!");
            LoadNextScene();
            return;
        }

        // Configurar el botón de skip
        if (skipButton != null)
        {
            skipButton.onClick.AddListener(SkipIntro);
            if (skipButtonCanvasGroup != null)
            {
                skipButtonCanvasGroup.alpha = 0f;
                StartCoroutine(FadeInSkipButton());
            }
        }

        // Crear los puntos de progreso
        CreateProgressDots();

        // Reproducir música
        if (audioSource != null && introMusic != null)
        {
            audioSource.clip = introMusic;
            audioSource.loop = true;
            audioSource.Play();
        }

        // Iniciar secuencia
        StartCoroutine(PlayIntroSequence());
    }

    private void Update()
    {
        if (sequenceComplete) return;

        bool shouldSkip = false;

        if (skipWithAnyKey && Input.anyKeyDown)
        {
            shouldSkip = true;
        }

        if (skipWithClick && (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)))
        {
            // No saltar si se hace click en el botón de skip
            if (skipButton != null && UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject == skipButton.gameObject)
            {
                shouldSkip = false;
            }
            else
            {
                shouldSkip = true;
            }
        }

        if (shouldSkip)
        {
            SkipIntro();
        }
    }

    private void CreateProgressDots()
    {
        if (progressDotsContainer == null || progressDotsPrefab == null) return;

        progressDots = new Image[introImages.Length];

        for (int i = 0; i < introImages.Length; i++)
        {
            GameObject dot = Instantiate(progressDotsPrefab, progressDotsContainer);
            Image dotImage = dot.GetComponent<Image>();
            
            if (dotImage != null)
            {
                progressDots[i] = dotImage;
                dotImage.color = i == 0 ? activeColor : inactiveColor;
            }
        }
    }

    private void UpdateProgressDots(int currentIndex)
    {
        if (progressDots == null) return;

        for (int i = 0; i < progressDots.Length; i++)
        {
            if (progressDots[i] != null)
            {
                progressDots[i].color = i == currentIndex ? activeColor : inactiveColor;
            }
        }
    }

    private IEnumerator FadeInSkipButton()
    {
        yield return new WaitForSeconds(skipButtonFadeDelay);

        if (skipButtonCanvasGroup == null) yield break;

        float elapsed = 0f;
        float duration = 0.5f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            skipButtonCanvasGroup.alpha = Mathf.Clamp01(elapsed / duration);
            yield return null;
        }

        skipButtonCanvasGroup.alpha = 1f;
    }

    private IEnumerator PlayIntroSequence()
    {
        for (int i = 0; i < introImages.Length; i++)
        {
            currentImageIndex = i;
            
            // Actualizar puntos de progreso
            UpdateProgressDots(i);

            // Sonido de transición
            if (i > 0 && audioSource != null && transitionSound != null)
            {
                audioSource.PlayOneShot(transitionSound);
            }

            // Fade in de imagen y texto
            yield return StartCoroutine(FadeToImage(introImages[i], i));

            // Esperar
            yield return new WaitForSeconds(displayDuration);

            // Fade out
            if (i < introImages.Length - 1)
            {
                yield return StartCoroutine(FadeOut());
            }
        }

        // Fade out final
        yield return StartCoroutine(FadeOut());

        sequenceComplete = true;
        LoadNextScene();
    }

    private IEnumerator FadeToImage(Sprite image, int index)
    {
        isTransitioning = true;

        // Cambiar imagen
        displayImage.sprite = image;
        displayImage.preserveAspect = true; // Mantener proporción

        // Cambiar texto si existe
        if (displayText != null && imageTexts != null && index < imageTexts.Length)
        {
            displayText.text = imageTexts[index];
        }

        // Fade in
        float elapsedTime = 0f;
        
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsedTime / fadeDuration);
            
            imageCanvasGroup.alpha = alpha;
            
            if (textCanvasGroup != null)
            {
                textCanvasGroup.alpha = alpha;
            }
            
            yield return null;
        }

        imageCanvasGroup.alpha = 1f;
        if (textCanvasGroup != null) textCanvasGroup.alpha = 1f;
        
        isTransitioning = false;
    }

    private IEnumerator FadeOut()
    {
        isTransitioning = true;
        float elapsedTime = 0f;
        
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = 1f - Mathf.Clamp01(elapsedTime / fadeDuration);
            
            imageCanvasGroup.alpha = alpha;
            
            if (textCanvasGroup != null)
            {
                textCanvasGroup.alpha = alpha;
            }
            
            yield return null;
        }

        imageCanvasGroup.alpha = 0f;
        if (textCanvasGroup != null) textCanvasGroup.alpha = 0f;
        
        isTransitioning = false;
    }

    private void SkipIntro()
    {
        if (isTransitioning || sequenceComplete) return;

        StopAllCoroutines();
        sequenceComplete = true;
        StartCoroutine(QuickFadeAndLoad());
    }

    private IEnumerator QuickFadeAndLoad()
    {
        float quickFadeDuration = 0.5f;
        float elapsedTime = 0f;
        
        while (elapsedTime < quickFadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = 1f - Mathf.Clamp01(elapsedTime / quickFadeDuration);
            
            imageCanvasGroup.alpha = alpha;
            if (textCanvasGroup != null) textCanvasGroup.alpha = alpha;
            if (skipButtonCanvasGroup != null) skipButtonCanvasGroup.alpha = alpha;
            
            yield return null;
        }

        LoadNextScene();
    }

    private void LoadNextScene()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            StartCoroutine(FadeOutAudio());
        }

        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.TransitionToScene(nextSceneName);
        }
        else
        {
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
        audioSource.volume = startVolume;
    }
}
