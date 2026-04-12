using System.Collections;
using System.Collections.Generic;
using CoopSplitTetris;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TetrisCoopPuzzle.Effects
{
    /// <summary>Animaciones numéricas del HUD y barra compartida.</summary>
    public partial class ScoreAnimator : MonoBehaviour
    {
        [SerializeField] GameManager gameManager;
        [SerializeField] TextMeshProUGUI sharedScoreLabel;
        [SerializeField] TextMeshProUGUI p1ScoreLabel;
        [SerializeField] TextMeshProUGUI p2ScoreLabel;
        [SerializeField] Image sharedProgressFill;
        [SerializeField] RectTransform comboPopupParent;
        [SerializeField] GameObject comboPopupPrefab;
        [SerializeField] Canvas rootCanvas;

        int _dispShared, _dispP1, _dispP2;
        float _dispFill;
        readonly List<Coroutine> _active = new();

        static float EaseOutExpo(float t)
        {
            if (t >= 1f) return 1f;
            return 1f - Mathf.Pow(2f, -10f * t);
        }

        void OnEnable()
        {
            if (gameManager == null) return;
            gameManager.OnScoresChanged += OnScores;
        }

        void OnDisable()
        {
            if (gameManager != null) gameManager.OnScoresChanged -= OnScores;
            foreach (var c in _active) if (c != null) StopCoroutine(c);
            _active.Clear();
        }

        void Start()
        {
            if (gameManager == null) return;
            _dispShared = gameManager.SharedScore;
            _dispP1 = gameManager.Player1Score;
            _dispP2 = gameManager.Player2Score;
            _dispFill = gameManager.WinTarget > 0 ? Mathf.Clamp01((float)_dispShared / gameManager.WinTarget) : 0f;
            ApplySharedVisuals(_dispShared, _dispFill);
            if (p1ScoreLabel) p1ScoreLabel.text = _dispP1.ToString();
            if (p2ScoreLabel) p2ScoreLabel.text = _dispP2.ToString();
        }

        void OnScores(int sh, int p1, int p2)
        {
            int f1 = _dispP1, f2 = _dispP2, fs = _dispShared;
            Track(StartCoroutine(AnimateScore(p1ScoreLabel, f1, p1, 0.35f, () => _dispP1 = p1)));
            Track(StartCoroutine(AnimateScore(p2ScoreLabel, f2, p2, 0.35f, () => _dispP2 = p2)));
            Track(StartCoroutine(AnimateSharedScore(fs, sh, () => _dispShared = sh)));
        }

        void Track(Coroutine c) => _active.Add(c);

        /// <summary>Cuenta de from a to con ease out expo y pulso de escala en el label.</summary>
        public IEnumerator AnimateScore(TMP_Text label, int fromValue, int toValue, float duration, System.Action onComplete = null)
        {
            if (label == null) { onComplete?.Invoke(); yield break; }
            var tr = label.transform;
            var baseScale = tr.localScale;
            float u = 0f;
            Coroutine pulse = StartCoroutine(PulseWhile(tr, baseScale, () => u < 1f));
            while (u < 1f)
            {
                u += Time.deltaTime / Mathf.Max(0.01f, duration);
                float e = EaseOutExpo(Mathf.Clamp01(u));
                int v = Mathf.RoundToInt(Mathf.Lerp(fromValue, toValue, e));
                label.text = v.ToString();
                yield return null;
            }
            label.text = toValue.ToString();
            tr.localScale = baseScale;
            if (pulse != null) StopCoroutine(pulse);
            onComplete?.Invoke();
        }

        IEnumerator PulseWhile(Transform tr, Vector3 baseScale, System.Func<bool> keep)
        {
            float ph = 0f;
            while (keep())
            {
                ph += Time.deltaTime * 6f;
                float m = 1f + Mathf.Sin(ph) * 0.075f;
                float peak = Mathf.Clamp01(Mathf.Sin(ph * 0.5f)) * 0.15f;
                tr.localScale = baseScale * (m + peak);
                yield return null;
            }
            tr.localScale = baseScale;
        }

        /// <summary>Actualiza número compartido, fill y color de barra según umbrales.</summary>
        public IEnumerator AnimateSharedScore(int fromValue, int toValue, System.Action onComplete = null)
        {
            float targetFill = gameManager != null && gameManager.WinTarget > 0
                ? Mathf.Clamp01((float)toValue / gameManager.WinTarget)
                : 0f;
            float startFill = _dispFill;
            float u = 0f;
            const float dur = 0.45f;
            while (u < 1f)
            {
                u += Time.deltaTime / dur;
                float e = EaseOutExpo(Mathf.Clamp01(u));
                int v = Mathf.RoundToInt(Mathf.Lerp(fromValue, toValue, e));
                float f = Mathf.Lerp(startFill, targetFill, e);
                ApplySharedVisuals(v, f);
                yield return null;
            }
            _dispFill = targetFill;
            ApplySharedVisuals(toValue, targetFill);
            onComplete?.Invoke();
        }

        void ApplySharedVisuals(int value, float fill01)
        {
            if (sharedScoreLabel) sharedScoreLabel.text = value.ToString();
            if (sharedProgressFill)
            {
                sharedProgressFill.fillAmount = fill01;
                sharedProgressFill.color = BarColorForScore(value, fill01);
            }
        }

        Color BarColorForScore(int shared, float fill)
        {
            if (shared >= 4800) return Color.Lerp(new Color(1f, 0.85f, 0.2f), Color.red, Mathf.Clamp01((shared - 4800) / 200f));
            if (shared >= 4000) return Color.Lerp(new Color(1f, 0.55f, 0.1f), new Color(1f, 0.3f, 0.1f), (shared - 4000) / 800f);
            if (shared >= 2500) return Color.Lerp(Color.yellow, new Color(1f, 0.7f, 0.1f), (shared - 2500) / 1500f);
            return Color.Lerp(Color.green, Color.yellow, Mathf.Clamp01(fill * 2f));
        }

        /// <summary>Golpe de escala rápido en el marcador compartido.</summary>
        public void PunchShared(float peak = 1.25f, float duration = 0.2f)
        {
            if (sharedScoreLabel == null) return;
            Track(StartCoroutine(PunchRoutine(sharedScoreLabel.transform, duration, peak)));
        }

        IEnumerator PunchRoutine(Transform tr, float duration, float peak)
        {
            Vector3 b = tr.localScale;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float p = Mathf.Sin((t / duration) * Mathf.PI);
                tr.localScale = b * Mathf.Lerp(1f, peak, p);
                yield return null;
            }
            tr.localScale = b;
        }

        /// <summary>Destello blanco en la barra y vuelta al color objetivo.</summary>
        public void FlashProgressWhite(float hold = 0.05f, float fade = 0.3f)
        {
            if (sharedProgressFill == null || gameManager == null) return;
            Track(StartCoroutine(FlashBarRoutine(hold, fade)));
        }

        IEnumerator FlashBarRoutine(float hold, float fade)
        {
            var img = sharedProgressFill;
            Color baseC = BarColorForScore(gameManager.SharedScore, img.fillAmount);
            img.color = Color.white;
            yield return new WaitForSeconds(hold);
            float t = 0f;
            while (t < fade)
            {
                t += Time.deltaTime;
                img.color = Color.Lerp(Color.white, baseC, t / fade);
                yield return null;
            }
            img.color = BarColorForScore(gameManager.SharedScore, img.fillAmount);
        }
    }
}

// ---- INSTRUCCIONES DE CONFIGURACIÓN ----
// 1) Crea un GameObject "ScoreAnimator" bajo el Canvas HUD y añade este componente.
// 2) Asigna GameManager, TMP de score compartido, P1 y P2, e Image (Filled) de progreso.
// 3) Combo: padre UI (RectTransform) para popups y prefab con TextMeshProUGUI + Outline (ver partial).
// 4) Root Canvas: el Canvas donde convertir world→UI para combos (mismo que el HUD).
// 5) Desactiva en UIManager la actualización directa de textos si usas solo este animador.
