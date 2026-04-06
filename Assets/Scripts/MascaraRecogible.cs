using UnityEngine;
using System.Collections;

public class MascaraRecogible : MonoBehaviour
{
    [Header("Configuración")]
    public Sprite spriteJugadorConMascara;
    public float duracionCambio = 2f;
    
    [Header("Configuración Visual")]
    public int ordenEnCapaMascara = 100;
    public Vector3 offsetPosicion = Vector3.zero;
    public Vector3 escalaSprite = Vector3.one;
    
    [Header("Efectos Opcionales")]
    public AudioClip sonidoRecoger;
    public GameObject efectoParticulas;

    private bool yaRecogido = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !yaRecogido)
        {
            yaRecogido = true;

            // Efectos
            if (sonidoRecoger != null)
            {
                AudioSource.PlayClipAtPoint(sonidoRecoger, transform.position);
            }

            if (efectoParticulas != null)
            {
                Instantiate(efectoParticulas, transform.position, Quaternion.identity);
            }

            // IMPORTANTE: Iniciar la corrutina en el JUGADOR, no en la máscara
            MonoBehaviour jugadorMono = other.GetComponent<MonoBehaviour>();
            if (jugadorMono != null)
            {
                jugadorMono.StartCoroutine(MostrarMascaraTemporal(other.gameObject));
            }

            // Destruir la máscara inmediatamente
            Destroy(gameObject);
        }
    }

    IEnumerator MostrarMascaraTemporal(GameObject jugador)
    {
        Debug.Log("=== INICIO: Mostrando máscara ===");
        
        PlayerMovement movimientoJugador = jugador.GetComponent<PlayerMovement>();
        Rigidbody2D rb = jugador.GetComponent<Rigidbody2D>();
        SpriteRenderer spriteOriginal = jugador.GetComponent<SpriteRenderer>();

        if (movimientoJugador == null || spriteOriginal == null)
        {
            Debug.LogError("Componentes no encontrados");
            yield break;
        }

        // Desactivar movimiento
        movimientoJugador.enabled = false;
        Debug.Log("PlayerMovement DESACTIVADO");

        // Detener jugador
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        // ===== CREAR SPRITE TEMPORAL =====
        GameObject spriteTemp = new GameObject("MascaraTemporal");
        spriteTemp.transform.position = jugador.transform.position + offsetPosicion;
        spriteTemp.transform.parent = jugador.transform;
        
        SpriteRenderer sr = spriteTemp.AddComponent<SpriteRenderer>();
        sr.sprite = spriteJugadorConMascara;
        sr.sortingOrder = ordenEnCapaMascara;
        spriteTemp.transform.localScale = escalaSprite;

        Debug.Log("Sprite temporal creado");

        // OCULTAR SPRITE ORIGINAL
        Color colorOriginal = spriteOriginal.color;
        spriteOriginal.color = new Color(1, 1, 1, 0);
        Debug.Log("Sprite original ocultado");

        // ===== ESPERAR =====
        Debug.Log("Esperando " + duracionCambio + " segundos...");
        yield return new WaitForSeconds(duracionCambio);
        Debug.Log("⭐ Tiempo de espera completado ⭐");

        // ===== LIMPIAR =====
        if (spriteTemp != null)
        {
            Destroy(spriteTemp);
            Debug.Log("Sprite temporal destruido");
        }

        // RESTAURAR COLOR
        if (spriteOriginal != null)
        {
            spriteOriginal.color = colorOriginal;
            Debug.Log("Color del sprite original restaurado");
        }

        // ===== REACTIVAR MOVIMIENTO =====
        if (movimientoJugador != null)
        {
            movimientoJugador.enabled = true;
            Debug.Log("✅ PlayerMovement REACTIVADO ✅");
        }

        Debug.Log("=== FIN: Restauración completa ===");
    }
}