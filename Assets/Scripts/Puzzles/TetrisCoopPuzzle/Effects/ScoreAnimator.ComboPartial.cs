using System.Collections;
using CoopSplitTetris;
using TMPro;
using UnityEngine;

namespace TetrisCoopPuzzle.Effects
{
    public partial class ScoreAnimator
    {
        /// <summary>Popup "COMBO xN" con escala y color según nivel.</summary>
        public void ShowComboEffect(int comboCount, Vector3 worldPosition)
        {
            if (comboPopupPrefab == null || comboPopupParent == null)
            {
                Debug.LogWarning("ScoreAnimator: falta prefab o padre para combo.");
                return;
            }
            var go = Instantiate(comboPopupPrefab, comboPopupParent);
            var rt = go.GetComponent<RectTransform>();
            var tmp = go.GetComponent<TextMeshProUGUI>();
            if (tmp != null)
            {
                tmp.text = "COMBO x" + comboCount;
                tmp.fontStyle = FontStyles.Bold;
                Color c = comboCount <= 2 ? Color.yellow : comboCount == 3 ? new Color(1f, 0.5f, 0f) : Color.red;
                tmp.color = c;
                tmp.outlineWidth = comboCount >= 4 ? 0.35f : 0.2f;
                tmp.outlineColor = comboCount >= 4 ? Color.yellow : Color.black;
            }
            if (rootCanvas != null && rt != null)
            {
                var cam = rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : rootCanvas.worldCamera;
                var sp = RectTransformUtility.WorldToScreenPoint(cam != null ? cam : Camera.main, worldPosition);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(comboPopupParent, sp, cam, out var local);
                rt.anchoredPosition = local;
            }
            Track(StartCoroutine(ComboAnimRoutine(rt, tmp, go)));
        }

        IEnumerator ComboAnimRoutine(RectTransform rt, TMP_Text tmp, GameObject go)
        {
            if (rt == null) yield break;
            float t = 0f;
            while (t < 0.15f) { t += Time.deltaTime; rt.localScale = Vector3.one * Mathf.Lerp(0f, 1.3f, t / 0.15f); yield return null; }
            t = 0f;
            while (t < 0.1f) { t += Time.deltaTime; rt.localScale = Vector3.one * Mathf.Lerp(1.3f, 1f, t / 0.1f); yield return null; }
            yield return new WaitForSeconds(0.6f);
            t = 0f;
            Color c0 = tmp != null ? tmp.color : Color.white;
            while (t < 0.35f)
            {
                t += Time.deltaTime;
                if (tmp != null)
                {
                    var c = c0; c.a = Mathf.Lerp(1f, 0f, t / 0.35f); tmp.color = c;
                }
                yield return null;
            }
            Destroy(go);
        }
    }
}

// ---- INSTRUCCIONES DE CONFIGURACIÓN ----
// 1) Prefab ComboPopup: Panel + TextMeshProUGUI, Outline opcional, pivot centrado, escala 1.
// 2) Asigna el prefab y un RectTransform padre (centro del canvas o overlay de juego).
// 3) Root Canvas debe tener worldCamera asignada si el modo no es Overlay.
// 4) Prueba con Debug llamando ShowComboEffect(3, board.transform.position) desde un botón temporal.
// 5) Ajusta tamaño de fuente en el prefab para legibilidad en split-screen.
