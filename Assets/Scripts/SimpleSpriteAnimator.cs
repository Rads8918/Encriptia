using UnityEngine;

/// <summary>
/// Animador simple para sprites sin usar el Animator de Unity
/// Útil para animaciones básicas de caída
/// </summary>
public class SimpleSpriteAnimator : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private Sprite[] animationFrames; // Array de sprites para la animación
    [SerializeField] private float frameRate = 10f; // Frames por segundo
    [SerializeField] private bool loop = true; // Si la animación se repite
    [SerializeField] private bool playOnStart = true;

    private SpriteRenderer spriteRenderer;
    private int currentFrame = 0;
    private float timer = 0f;
    private bool isPlaying = false;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (spriteRenderer == null)
        {
            Debug.LogError("SimpleSpriteAnimator requiere un SpriteRenderer en el mismo GameObject!");
            return;
        }

        if (animationFrames.Length == 0)
        {
            Debug.LogWarning("No hay frames de animación asignados en SimpleSpriteAnimator!");
            return;
        }

        if (playOnStart)
        {
            Play();
        }
    }

    private void Update()
    {
        if (!isPlaying || animationFrames.Length == 0) return;

        timer += Time.deltaTime;

        if (timer >= 1f / frameRate)
        {
            timer = 0f;
            currentFrame++;

            if (currentFrame >= animationFrames.Length)
            {
                if (loop)
                {
                    currentFrame = 0;
                }
                else
                {
                    currentFrame = animationFrames.Length - 1;
                    isPlaying = false;
                }
            }

            spriteRenderer.sprite = animationFrames[currentFrame];
        }
    }

    public void Play()
    {
        isPlaying = true;
        currentFrame = 0;
        timer = 0f;
        
        if (animationFrames.Length > 0)
        {
            spriteRenderer.sprite = animationFrames[0];
        }
    }

    public void Stop()
    {
        isPlaying = false;
    }

    public void Pause()
    {
        isPlaying = false;
    }

    public void Resume()
    {
        isPlaying = true;
    }
}
