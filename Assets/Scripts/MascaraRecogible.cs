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

            if (sonidoRecoger != null)
                AudioSource.PlayClipAtPoint(sonidoRecoger, transform.position);

            if (efectoParticulas != null)
                Instantiate(efectoParticulas, transform.position, Quaternion.identity);

            MonoBehaviour jugadorMono = other.GetComponent<MonoBehaviour>();
            if (jugadorMono != null)
                jugadorMono.StartCoroutine(MostrarMascaraTemporal(other.gameObject));

            Destroy(gameObject);
        }
    }

    IEnumerator MostrarMascaraTemporal(GameObject jugador)
    {
        Debug.Log("=== INICIO: Mostrando máscara ===");

        MonoBehaviour movimientoJugador = jugador.GetComponent<MovimientoP1>() as MonoBehaviour
            ?? jugador.GetComponent<MovimientoP2>() as MonoBehaviour;

        Rigidbody2D rb = jugador.GetComponent<Rigidbody2D>();
        SpriteRenderer spriteOriginal = jugador.GetComponent<SpriteRenderer>();

        if (movimientoJugador == null || spriteOriginal == null)
        {
            Debug.LogError("Componentes no encontrados");
            yield break;
        }

        movimientoJugador.enabled = false;
        Debug.Log("Movimiento DESACTIVADO");

        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        GameObject spriteTemp = new GameObject("MascaraTemporal");
        spriteTemp.transform.position = jugador.transform.position + offsetPosicion;
        spriteTemp.transform.parent = jugador.transform;

        SpriteRenderer sr = spriteTemp.AddComponent<SpriteRenderer>();
        sr.sprite = spriteJugadorConMascara;
        sr.sortingOrder = ordenEnCapaMascara;
        spriteTemp.transform.localScale = escalaSprite;
        Debug.Log("Sprite temporal creado");

        Color colorOriginal = spriteOriginal.color;
        spriteOriginal.color = new Color(1, 1, 1, 0);
        Debug.Log("Sprite original ocultado");

        Debug.Log("Esperando " + duracionCambio + " segundos...");
        yield return new WaitForSeconds(duracionCambio);
        Debug.Log("Tiempo de espera completado");

        if (spriteTemp != null)
        {
            Destroy(spriteTemp);
            Debug.Log("Sprite temporal destruido");
        }

        if (spriteOriginal != null)
        {
            spriteOriginal.color = colorOriginal;
            Debug.Log("Color del sprite original restaurado");
        }

        if (movimientoJugador != null)
        {
            movimientoJugador.enabled = true;
            Debug.Log("Movimiento REACTIVADO");
        }

        Debug.Log("=== FIN: Restauración completa ===");
    }
}