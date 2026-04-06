using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class LeverPuzzleManager : MonoBehaviour
{
    [Header("Puzzle Configuration")]
    [SerializeField] private int[] correctSequence = new int[] { 0, 2, 1 }; // Orden correcto: 1°, 3°, 2° (índices 0, 2, 1)
    [SerializeField] private float timeLimit = 10f; // Tiempo límite en segundos

    [Header("Lever References")]
    [SerializeField] private Lever[] levers; // Array de las 3 palancas

    [Header("Door Animation")]
    [SerializeField] private Transform doorTopHalf; // Mitad superior de la puerta
    [SerializeField] private Transform doorBottomHalf; // Mitad inferior de la puerta
    [SerializeField] private float doorOpenDistance = 3f; // Distancia que se mueve cada mitad
    [SerializeField] private float doorOpenSpeed = 2f; // Velocidad de apertura

    [Header("Door Audio")]
    [SerializeField] private AudioSource doorAudioSource;
    [SerializeField] private AudioClip doorUnlockSound; // Sonido al desbloquear
    [SerializeField] private AudioClip doorOpeningSound; // Sonido al abrir (puede ser loop)
    [SerializeField] private AudioClip doorOpenedSound; // Sonido final al terminar de abrir

    [Header("Scene Transition")]
    [SerializeField] private string nextSceneName; // Escena siguiente
    [SerializeField] private bool autoTransition = true; // Cambiar automáticamente al abrir la puerta
    [SerializeField] private float transitionDelay = 2f; // Delay antes de cambiar escena

    [Header("Debug")]
    [SerializeField] private bool showDebugMessages = false; // Solo mensajes en consola, no en pantalla

    private List<int> currentSequence = new List<int>();
    private float timer = 0f;
    private bool timerActive = false;
    private bool puzzleSolved = false;
    private bool doorIsOpening = false;
    private bool doorIsOpen = false;

    private Vector3 doorTopStartPos;
    private Vector3 doorBottomStartPos;

    private void Start()
    {
        // Validar referencias
        if (levers == null || levers.Length != 3)
        {
            Debug.LogError("Se necesitan exactamente 3 palancas asignadas!");
            return;
        }

        // Guardar posiciones iniciales de las puertas
        if (doorTopHalf != null)
        {
            doorTopStartPos = doorTopHalf.position;
        }

        if (doorBottomHalf != null)
        {
            doorBottomStartPos = doorBottomHalf.position;
        }

        // Configurar Audio Source
        if (doorAudioSource == null && (doorTopHalf != null || doorBottomHalf != null))
        {
            doorAudioSource = gameObject.AddComponent<AudioSource>();
        }
        
        if (doorAudioSource != null)
        {
            // IMPORTANTE: Configurar para que NO reproduzca al inicio
            doorAudioSource.playOnAwake = false;
            doorAudioSource.loop = false;
            doorAudioSource.Stop(); // Asegurar que esté detenido
        }

        // Desactivar interacción en todas las palancas al inicio
        SetLeversInteractable(true);
    }

    private void Update()
    {
        // Actualizar timer si está activo
        if (timerActive && !puzzleSolved)
        {
            timer += Time.deltaTime;

            if (timer >= timeLimit)
            {
                // Tiempo agotado, resetear puzzle
                DebugLog("¡Tiempo agotado! Reseteando puzzle...");
                ResetPuzzle();
            }
        }
    }

    /// <summary>
    /// Llamado cuando una palanca es activada
    /// </summary>
    public void OnLeverPulled(int leverIndex)
    {
        if (puzzleSolved) return;

        DebugLog($"Palanca {leverIndex} activada");

        // Agregar a la secuencia actual
        currentSequence.Add(leverIndex);

        // Si es la primera palanca, iniciar el timer
        if (currentSequence.Count == 1)
        {
            StartTimer();
        }

        // Desactivar interacción mientras se está en el puzzle
        SetLeversInteractable(false);

        // Verificar si se completó la secuencia
        if (currentSequence.Count == correctSequence.Length)
        {
            CheckSolution();
        }
        else
        {
            // Reactivar interacción para las palancas que no han sido usadas
            SetLeversInteractable(true);
        }
    }

    private void StartTimer()
    {
        timerActive = true;
        timer = 0f;
        DebugLog("Timer iniciado. Tienes " + timeLimit + " segundos.");
    }

    private void StopTimer()
    {
        timerActive = false;
        timer = 0f;
    }

    private void CheckSolution()
    {
        StopTimer();

        bool isCorrect = true;

        // Verificar si la secuencia es correcta
        for (int i = 0; i < correctSequence.Length; i++)
        {
            if (currentSequence[i] != correctSequence[i])
            {
                isCorrect = false;
                break;
            }
        }

        if (isCorrect)
        {
            DebugLog("¡Puzzle resuelto correctamente!");
            SolvePuzzle();
        }
        else
        {
            DebugLog("Secuencia incorrecta. Reseteando...");
            StartCoroutine(DelayedReset(1f)); // Pequeño delay antes de resetear
        }
    }

    private void SolvePuzzle()
    {
        puzzleSolved = true;
        SetLeversInteractable(false);

        // Iniciar animación de puerta
        StartCoroutine(OpenDoor());
    }

    private IEnumerator OpenDoor()
    {
        if (doorIsOpening || doorIsOpen) yield break;

        doorIsOpening = true;

        // Sonido de desbloqueo
        if (doorAudioSource != null && doorUnlockSound != null)
        {
            doorAudioSource.PlayOneShot(doorUnlockSound);
        }

        // Pequeño delay antes de empezar a abrir
        yield return new WaitForSeconds(0.5f);

        // Sonido de apertura
        if (doorAudioSource != null && doorOpeningSound != null)
        {
            doorAudioSource.clip = doorOpeningSound;
            doorAudioSource.loop = true;
            doorAudioSource.Play();
        }

        // Calcular posiciones finales
        Vector3 topTargetPos = doorTopStartPos + Vector3.up * doorOpenDistance;
        Vector3 bottomTargetPos = doorBottomStartPos + Vector3.down * doorOpenDistance;

        float elapsedTime = 0f;
        float duration = doorOpenDistance / doorOpenSpeed;

        // Animar las puertas
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;

            if (doorTopHalf != null)
            {
                doorTopHalf.position = Vector3.Lerp(doorTopStartPos, topTargetPos, t);
            }

            if (doorBottomHalf != null)
            {
                doorBottomHalf.position = Vector3.Lerp(doorBottomStartPos, bottomTargetPos, t);
            }

            yield return null;
        }

        // Asegurar posiciones finales
        if (doorTopHalf != null) doorTopHalf.position = topTargetPos;
        if (doorBottomHalf != null) doorBottomHalf.position = bottomTargetPos;

        // Detener sonido de apertura
        if (doorAudioSource != null && doorAudioSource.isPlaying && doorOpeningSound != null)
        {
            doorAudioSource.loop = false;
            doorAudioSource.Stop();
        }

        // Sonido de puerta completamente abierta
        if (doorAudioSource != null && doorOpenedSound != null)
        {
            doorAudioSource.PlayOneShot(doorOpenedSound);
        }

        doorIsOpening = false;
        doorIsOpen = true;

        DebugLog("¡Puerta abierta!");

        // Transición automática a la siguiente escena
        if (autoTransition)
        {
            yield return new WaitForSeconds(transitionDelay);
            TransitionToNextScene();
        }
    }

    private void ResetPuzzle()
    {
        StopTimer();

        // Resetear todas las palancas
        foreach (Lever lever in levers)
        {
            if (lever != null)
            {
                lever.ResetLever();
            }
        }

        // Limpiar secuencia
        currentSequence.Clear();

        // Reactivar interacción
        SetLeversInteractable(true);

        DebugLog("Puzzle reseteado. Intenta de nuevo.");
    }

    private IEnumerator DelayedReset(float delay)
    {
        yield return new WaitForSeconds(delay);
        ResetPuzzle();
    }

    private void SetLeversInteractable(bool value)
    {
        foreach (Lever lever in levers)
        {
            if (lever != null)
            {
                // Solo reactivar las que no están bajadas
                if (value)
                {
                    lever.SetCanInteract(!lever.IsDown());
                }
                else
                {
                    lever.SetCanInteract(false);
                }
            }
        }
    }

    private void TransitionToNextScene()
    {
        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogWarning("No se especificó una escena siguiente!");
            return;
        }

        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.TransitionToScene(nextSceneName);
        }
        else
        {
            Debug.LogWarning("SceneTransitionManager no encontrado. Cargando escena directamente...");
            UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneName);
        }
    }

    private void DebugLog(string message)
    {
        if (showDebugMessages)
        {
            Debug.Log("[LeverPuzzle] " + message);
        }
    }

    /// <summary>
    /// Método público para forzar la transición (por si quieres un trigger de entrada)
    /// </summary>
    public void ForceDoorTransition()
    {
        if (doorIsOpen && !string.IsNullOrEmpty(nextSceneName))
        {
            TransitionToNextScene();
        }
    }
}