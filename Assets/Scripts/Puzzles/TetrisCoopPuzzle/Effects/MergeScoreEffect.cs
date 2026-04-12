using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TetrisCoopPuzzle.Effects
{
    /// <summary>Etiquetas flotantes que convergen al marcador central.</summary>
    public class MergeScoreEffect : MonoBehaviour
    {
        public static MergeScoreEffect Instance { get; private set; }

        [SerializeField] RectTransform p1Start;
        [SerializeField] RectTransform p2Start;
        [SerializeField] RectTransform sharedTarget;
        [SerializeField] GameObject floatingLabelPrefab;
        [SerializeField] RectTransform uiRoot;
        [SerializeField] ScoreAnimator scoreAnimator;
        [SerializeField] Canvas canvas;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        void OnDestroy() { if (Instance == this) Instance = null; }

        void OnDisable() => StopAllCoroutines();

        /// <summary>Animación Bezier de +pts desde cada panel hacia el centro.</summary>
        public void TriggerMerge(int p1Points, int p2Points, int totalAdded)
        {
            if (totalAdded <= 0) return;
            if (floatingLabelPrefab == null || uiRoot == null) return;
            StartCoroutine(RunMerge(p1Points, p2Points, totalAdded));
        }

        IEnumerator RunMerge(int p1Points, int p2Points, int totalAdded)
        {
            Vector2 mid = GetLocal(p1Start, p2Start);
            var a = SpawnLabel(p1Points, p1Start);
            var b = SpawnLabel(p2Points, p2Start);
            Vector2 end = sharedTarget != null ? sharedTarget.anchoredPosition : Vector2.zero;
            float t = 0f;
            const float dur = 0.55f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float u = Mathf.Clamp01(t / dur);
                float e = 1f - Mathf.Pow(1f - u, 3f);
                if (a.rt != null) StepBezier(a.rt, a.start, mid, end, e, a.tmp, u);
                if (b.rt != null) StepBezier(b.rt, b.start, mid, end, e, b.tmp, u);
                yield return null;
            }
            if (a.go != null) Destroy(a.go);
            if (b.go != null) Destroy(b.go);
            if (p1Points > 0 || p2Points > 0)
            {
                scoreAnimator?.PunchShared(1.25f, 0.2f);
                scoreAnimator?.FlashProgressWhite(0.05f, 0.3f);
            }
        }

        static Vector2 GetLocal(RectTransform a, RectTransform b)
        {
            if (a == null || b == null) return Vector2.zero;
            return (a.anchoredPosition + b.anchoredPosition) * 0.5f + Vector2.up * 40f;
        }

        (GameObject go, RectTransform rt, TMP_Text tmp, Vector2 start) SpawnLabel(int pts, RectTransform from)
        {
            if (from == null || pts <= 0) return (null, null, null, Vector2.zero);
            var go = Instantiate(floatingLabelPrefab, uiRoot);
            var rt = go.GetComponent<RectTransform>();
            var tmp = go.GetComponent<TextMeshProUGUI>();
            if (tmp != null) { tmp.text = "+" + pts + " pts"; tmp.color = Color.white; }
            rt.anchoredPosition = from.anchoredPosition;
            rt.localScale = Vector3.one;
            return (go, rt, tmp, from.anchoredPosition);
        }

        static void StepBezier(RectTransform rt, Vector2 p0, Vector2 p1, Vector2 p2, float u, TMP_Text tmp, float fadeU)
        {
            Vector2 pos = QuadBezier(p0, p1, p2, u);
            rt.anchoredPosition = pos;
            rt.localScale = Vector3.one * Mathf.Lerp(1f, 0.45f, u);
            if (tmp != null)
            {
                var c = tmp.color;
                c.a = Mathf.Lerp(1f, 0.1f, fadeU);
                tmp.color = c;
            }
        }

        static Vector2 QuadBezier(Vector2 a, Vector2 b, Vector2 c, float t)
        {
            float o = 1f - t;
            return o * o * a + 2f * o * t * b + t * t * c;
        }
    }
}

// ---- INSTRUCCIONES DE CONFIGURACIÓN ----
// 1) GameObject "MergeScoreEffect" en el Canvas: asigna RectTransforms de inicio P1 (izq), P2 (der) y destino (centro score).
// 2) Prefab flotante: TMP con texto "+0 pts", anclaje centro, escala 1.
// 3) UI Root: RectTransform padre (mismo canvas). Canvas: referencia para cámara en World Space.
// 4) Arrastra ScoreAnimator para punch + flash al llegar las etiquetas.
// 5) GameManager debe tener referencia a este componente para TriggerMerge tras cada suma de puntos.
