using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class BotonPixelArt : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Efectos Visuales")]
    public float escalaHover = 1.1f;
    public float escalaClick = 0.95f;
    public float velocidadAnimacion = 10f;

    [Header("Colores")]
    public Color colorNormal = new Color(0.9f, 0.85f, 0.7f); // Beige/arena
    public Color colorHover = new Color(1f, 0.95f, 0.8f); // Más claro
    public Color colorPresionado = new Color(0.8f, 0.7f, 0.5f); // Más oscuro

    [Header("Audio (Opcional)")]
    public AudioClip sonidoHover;
    public AudioClip sonidoClick;

    private Vector3 escalaOriginal;
    private Vector3 escalaObjetivo;
    private Image imagen;
    private Text texto;
    private AudioSource audioSource;
    private bool presionado = false;

    void Start()
    {
        escalaOriginal = transform.localScale;
        escalaObjetivo = escalaOriginal;

        imagen = GetComponent<Image>();
        texto = GetComponentInChildren<Text>();

        // Crear AudioSource si no existe
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null && (sonidoHover != null || sonidoClick != null))
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }

        // Aplicar color inicial
        if (imagen != null)
        {
            imagen.color = colorNormal;
        }
    }

    void Update()
    {
        // Animación suave de escala
        transform.localScale = Vector3.Lerp(transform.localScale, escalaObjetivo, Time.deltaTime * velocidadAnimacion);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!presionado)
        {
            escalaObjetivo = escalaOriginal * escalaHover;

            if (imagen != null)
            {
                imagen.color = colorHover;
            }

            // Reproducir sonido de hover
            if (audioSource != null && sonidoHover != null)
            {
                audioSource.PlayOneShot(sonidoHover);
            }
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!presionado)
        {
            escalaObjetivo = escalaOriginal;

            if (imagen != null)
            {
                imagen.color = colorNormal;
            }
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        presionado = true;
        escalaObjetivo = escalaOriginal * escalaClick;

        if (imagen != null)
        {
            imagen.color = colorPresionado;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        presionado = false;
        escalaObjetivo = escalaOriginal * escalaHover;

        if (imagen != null)
        {
            imagen.color = colorHover;
        }

        // Reproducir sonido de click
        if (audioSource != null && sonidoClick != null)
        {
            audioSource.PlayOneShot(sonidoClick);
        }
    }
}