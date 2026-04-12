using System.Collections;
using TMPro;
using UnityEngine;

namespace TetrisCoopPuzzle.Effects
{
    public partial class LevelUpEffect
    {
        IEnumerator ProcessQueue()
        {
            _busy = true;
            while (_queue.Count > 0)
            {
                int L = _queue.Dequeue();
                yield return StartCoroutine(PlayLevelUp(L));
            }
            _busy = false;
        }

        IEnumerator PlayLevelUp(int level)
        {
            Color accent = AccentForLevel(level);
            GameObject banner = null;
            TMP_Text tmp = null;
            RectTransform brt = null;
            if (bannerPrefab != null && bannerParent != null)
            {
                banner = Instantiate(bannerPrefab, bannerParent);
                brt = banner.GetComponent<RectTransform>();
                tmp = banner.GetComponent<TextMeshProUGUI>();
                if (tmp != null) tmp.text = "¡NIVEL " + level + "!";
                if (brt != null) brt.anchoredPosition = new Vector2(0f, 420f);
            }
            foreach (var b in boards) b?.ApplyBorderTint(accent);
            float t = 0f;
            while (t < 0.12f) { t += Time.deltaTime; foreach (var b in boards) b?.ApplyBorderTint(Color.Lerp(Color.white, accent, t / 0.12f)); yield return null; }
            if (levelUpRingPrefab != null && overlayCanvas != null)
            {
                Vector3 pos = overlayCanvas.transform.position;
                var ring = Instantiate(levelUpRingPrefab, pos, Quaternion.identity);
                ring.Emit(60);
                Destroy(ring.gameObject, 2f);
            }
            t = 0f;
            Color a0 = _lastAccent;
            while (t < 0.5f)
            {
                t += Time.deltaTime;
                Color c = Color.Lerp(a0, accent, t / 0.5f);
                foreach (var b in boards) b?.ApplyBorderTint(c);
                yield return null;
            }
            if (brt != null)
            {
                t = 0f;
                while (t < 0.35f) { t += Time.deltaTime; float e = 1f - Mathf.Pow(1f - t / 0.35f, 3f); brt.anchoredPosition = new Vector2(0f, Mathf.Lerp(420f, 0f, e) + Mathf.Sin(e * Mathf.PI) * 18f); yield return null; }
            }
            yield return new WaitForSeconds(1.5f);
            if (brt != null)
            {
                t = 0f;
                while (t < 0.35f) { t += Time.deltaTime; brt.anchoredPosition = new Vector2(0f, Mathf.Lerp(0f, 420f, t / 0.35f)); yield return null; }
            }
            if (banner != null) Destroy(banner);
            yield return new WaitForSeconds(0.3f);
            gameManager?.CommitGravityLevel(level);
            _lastAccent = accent;
            Debug.Log("Nivel " + level + " aplicado a la gravedad tras animación.");
        }
    }
}

// ---- INSTRUCCIONES DE CONFIGURACIÓN ----
// 1) Ajusta Banner Parent al centro superior del Canvas overlay (anchor stretch-top).
// 2) El anillo de partículas debe tener forma radial y emisión por script Emit(60).
// 3) Boards: referencias a los componentes Board de cada jugador para teñir bordes.
// 4) Si falta prefab de banner, solo se ejecutan bordes + anillo + CommitGravityLevel.
// 5) Prueba subiendo puntos rápido para encolar varios niveles seguidos.
