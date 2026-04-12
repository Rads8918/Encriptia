using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace CoopSplitTetris
{
    /// <summary>HUD central y paneles de victoria/derrota con TMP y barra animada.</summary>
    public class UIManager : MonoBehaviour
    {
        [SerializeField] GameManager gameManager;
        [SerializeField] TextMeshProUGUI sharedScoreText;
        [SerializeField] TextMeshProUGUI p1ScoreText;
        [SerializeField] TextMeshProUGUI p2ScoreText;
        [SerializeField] TextMeshProUGUI levelText;
        [SerializeField] TextMeshProUGUI levelUpBanner;
        [SerializeField] Image sharedProgressFill;
        [SerializeField] GameObject winScreen;
        [SerializeField] GameObject loseScreen;
        [SerializeField] float barLerpSpeed = 4f;
        [SerializeField] float levelUpPulse = 0.35f;

        float _displayedBar;
        Coroutine _barCo;
        Vector3 _bannerBaseScale = Vector3.one;

        void OnEnable()
        {
            if (gameManager == null) return;
            gameManager.OnScoresChanged += OnScores;
            gameManager.OnLevelChanged += OnLevel;
        }

        void OnDisable()
        {
            if (gameManager == null) return;
            gameManager.OnScoresChanged -= OnScores;
            gameManager.OnLevelChanged -= OnLevel;
        }

        void Start()
        {
            if (levelUpBanner != null) _bannerBaseScale = levelUpBanner.transform.localScale;
            if (gameManager != null)
                RefreshAll(gameManager.SharedScore, gameManager.Player1Score, gameManager.Player2Score, gameManager.CurrentLevel);
            else
                RefreshAll(0, 0, 0, 1);
        }

        void OnScores(int shared, int p1, int p2)
        {
            if (sharedScoreText) sharedScoreText.text = shared.ToString();
            if (p1ScoreText) p1ScoreText.text = p1.ToString();
            if (p2ScoreText) p2ScoreText.text = p2.ToString();
            float t = gameManager != null && gameManager.WinTarget > 0
                ? Mathf.Clamp01((float)shared / gameManager.WinTarget)
                : 0f;
            if (_barCo != null) StopCoroutine(_barCo);
            _barCo = StartCoroutine(AnimateBar(t));
        }

        IEnumerator AnimateBar(float target)
        {
            while (Mathf.Abs(_displayedBar - target) > 0.002f)
            {
                _displayedBar = Mathf.Lerp(_displayedBar, target, Time.deltaTime * barLerpSpeed);
                if (sharedProgressFill) sharedProgressFill.fillAmount = _displayedBar;
                yield return null;
            }
            _displayedBar = target;
            if (sharedProgressFill) sharedProgressFill.fillAmount = target;
            _barCo = null;
        }

        void OnLevel(int lv)
        {
            if (levelText) levelText.text = "Nivel " + lv;
            if (levelUpBanner != null) StartCoroutine(LevelUpPulse());
        }

        IEnumerator LevelUpPulse()
        {
            levelUpBanner.gameObject.SetActive(true);
            levelUpBanner.text = "¡NIVEL UP!";
            var tr = levelUpBanner.transform;
            float t = 0f;
            while (t < levelUpPulse)
            {
                t += Time.deltaTime;
                float s = 1f + Mathf.Sin(t / levelUpPulse * Mathf.PI) * 0.35f;
                tr.localScale = _bannerBaseScale * s;
                yield return null;
            }
            tr.localScale = _bannerBaseScale;
            levelUpBanner.gameObject.SetActive(false);
        }

        void RefreshAll(int sh, int p1, int p2, int lv)
        {
            OnScores(sh, p1, p2);
            if (levelText) levelText.text = "Nivel " + lv;
        }
    }
}

// ---- INSTRUCCIONES DE CONFIGURACIÓN (ESPAÑOL) ----
// 1) Canvas: Render Mode World Space; posición frente a las cámaras y escala para cubrir pantalla.
// 2) Cámaras: Main P1 → Rect (0,0,0.5,1); P2 → Rect (0.5,0,0.5,1). Culling Mask: solo capa del tablero de ese jugador (+ UI si aplica).
// 3) Capas: crea "BoardP1" y "BoardP2"; asigna cada jerarquía Grid/Tilemaps a su capa. Depth/orden de cámara: P1=0, P2=1 o Clear Depth Only en una.
// 4) UI: panel izquierdo TMP puntos P1; derecho TMP P2; centro TMP score compartido, Image (Filled) barra hacia 5000, TMP nivel, banner "NIVEL UP".
// 5) Victoria/derrota los gestiona EndScreenManager; este HUD solo muestra nivel y delega scores a ScoreAnimator si existe.
