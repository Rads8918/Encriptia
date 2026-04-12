using UnityEngine;
using System.Collections;

public class FallingSceneController : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string nextSceneName; // Escena a la que ir después de caer
    [SerializeField] private float scenesDuration = 3f; // Duración de la escena de caída

    [Header("Falling Animation")]
    [SerializeField] private Transform playerSprite; // Referencia al sprite del jugador
    [SerializeField] private float fallSpeed = 5f; // Velocidad de caída
    [SerializeField] private float rotationSpeed = 180f; // Velocidad de rotación (opcional)
    [SerializeField] private bool rotateWhileFalling = true; // Si quieres que rote mientras cae

    [Header("Audio Settings")]
    [SerializeField] private AudioSource fallingAudioSource;
    [SerializeField] private AudioClip fallingSound;
    [SerializeField] private float initialVolume = 0.3f;
    [SerializeField] private float maxVolume = 1f;
    [SerializeField] private float volumeIncreaseSpeed = 0.5f; // Velocidad de aumento del volumen

    private float currentVolume;

    private void Start()
    {
        // Configurar el audio
        if (fallingAudioSource != null && fallingSound != null)
        {
            fallingAudioSource.clip = fallingSound;
            fallingAudioSource.loop = true;
            currentVolume = initialVolume;
            fallingAudioSource.volume = currentVolume;
            fallingAudioSource.Play();
        }

        // Iniciar la corrutina para cambiar de escena después del tiempo especificado
        StartCoroutine(TransitionAfterDelay());
    }

    private void Update()
    {
        // Animar la caída del sprite
        if (playerSprite != null)
        {
            // Mover hacia abajo
            playerSprite.position += Vector3.down * fallSpeed * Time.deltaTime;

            // Rotar (opcional, da efecto de caída más dinámico)
            if (rotateWhileFalling)
            {
                playerSprite.Rotate(0f, 0f, -rotationSpeed * Time.deltaTime);
            }
        }

        // Aumentar el volumen gradualmente
        if (fallingAudioSource != null && currentVolume < maxVolume)
        {
            currentVolume += volumeIncreaseSpeed * Time.deltaTime;
            currentVolume = Mathf.Min(currentVolume, maxVolume);
            fallingAudioSource.volume = currentVolume;
        }
    }

    private IEnumerator TransitionAfterDelay()
    {
        // Esperar el tiempo especificado
        yield return new WaitForSeconds(scenesDuration);

        // Fade out del audio antes de cambiar de escena
        if (fallingAudioSource != null)
        {
            float fadeTime = 0.5f;
            float startVolume = fallingAudioSource.volume;
            float elapsed = 0f;

            while (elapsed < fadeTime)
            {
                elapsed += Time.deltaTime;
                fallingAudioSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / fadeTime);
                yield return null;
            }

            fallingAudioSource.Stop();
        }

        // Cambiar a la siguiente escena
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.TransitionToScene(nextSceneName);
        }
        else
        {
            Debug.LogError("SceneTransitionManager no encontrado!");
        }
    }
}
