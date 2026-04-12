using System.Collections;
using System.Collections.Generic;
using CoopSplitTetris;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace TetrisCoopPuzzle.Effects
{
    public partial class LineClearEffect
    {
        IEnumerator TetrisRoutine(Tilemap map, List<int> rows, List<Color> colors)
        {
            StartCoroutine(ShakeRoutine(0.2f, 0.5f));
            if (audioSource != null && tetrisSfx != null) audioSource.PlayOneShot(tetrisSfx);
            if (fullScreenFlashImage != null)
            {
                fullScreenFlashImage.gameObject.SetActive(true);
                var c = fullScreenFlashImage.color; c.a = 0.4f; fullScreenFlashImage.color = c;
                StartCoroutine(FadeFlash());
            }
            Vector3 bottom = map.CellToWorld(new Vector3Int(Board.Width / 2, 0, 0));
            if (tetrisParticlesPrefab != null)
            {
                var ps = Instantiate(tetrisParticlesPrefab, bottom, Quaternion.identity);
                ps.Emit(80);
                Destroy(ps.gameObject, 2.5f);
            }
            if (tetrisTextPrefab != null && tetrisTextParent != null)
            {
                var go = Instantiate(tetrisTextPrefab, tetrisTextParent);
                var tmp = go.GetComponent<TextMeshProUGUI>();
                if (tmp != null) tmp.text = "TETRIS!";
                StartCoroutine(PopText(go.transform, tmp));
            }
            yield return new WaitForSeconds(0.6f);
        }

        IEnumerator FadeFlash()
        {
            float t = 0f;
            const float d = 0.4f;
            while (t < d)
            {
                t += Time.deltaTime;
                if (fullScreenFlashImage != null)
                {
                    var c = fullScreenFlashImage.color;
                    c.a = Mathf.Lerp(0.4f, 0f, t / d);
                    fullScreenFlashImage.color = c;
                }
                yield return null;
            }
            if (fullScreenFlashImage != null) fullScreenFlashImage.gameObject.SetActive(false);
        }

        IEnumerator PopText(Transform tr, TMP_Text tmp)
        {
            float t = 0f;
            while (t < 0.2f) { t += Time.deltaTime; tr.localScale = Vector3.one * Mathf.Lerp(0f, 1.2f, t / 0.2f); yield return null; }
            t = 0f;
            while (t < 0.15f) { t += Time.deltaTime; tr.localScale = Vector3.one * Mathf.Lerp(1.2f, 1f, t / 0.15f); yield return null; }
            yield return new WaitForSeconds(0.8f);
            t = 0f;
            while (t < 0.35f && tmp != null)
            {
                t += Time.deltaTime;
                var c = tmp.color; c.a = Mathf.Lerp(1f, 0f, t / 0.35f); tmp.color = c;
                yield return null;
            }
            if (tr != null && tr.gameObject != null) Destroy(tr.gameObject);
        }
    }
}

// ---- INSTRUCCIONES DE CONFIGURACIÓN ----
// 1) TetrisParticles: subida en eje Y, color blanco/dorado mezclado en Gradient del módulo Color over Lifetime.
// 2) TetrisSFX: clip corto distintivo; AudioSource 2D en el mismo GameObject que LineClearEffect.
// 3) Full screen Image debe cubrir ambos viewports (Canvas Overlay raíz).
// 4) Texto TETRIS: TMP centrado en el padre; fuente bold grande.
// 5) Prueba con PlayLineClear(4, filas, tilemap, colores) desde contexto de juego real.
