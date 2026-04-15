using System.Collections;
using CoopSplitTetris;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TetrisCoopPuzzle.Effects
{
    /// <summary>Victoria con cambio de escena y derrota con panel de reintento.</summary>
    public class EndScreenManager : MonoBehaviour
    {
        [SerializeField] GameManager gameManager;
        [SerializeField] string nextSceneName = "Hub";
        [SerializeField] string loseReturnSceneName = "Hub";
        [SerializeField] float loseReturnDelaySeconds = 1.25f;
        [SerializeField] ParticleSystem confettiPrefab;
        [SerializeField] Transform confettiPointP1;
        [SerializeField] Transform confettiPointP2;
        [SerializeField] RectTransform victoryBannerParent;
        [SerializeField] GameObject victoryBannerPrefab;
        [SerializeField] GameObject losePanelRoot;
        [SerializeField] TextMeshProUGUI loseTitle;
        [SerializeField] TextMeshProUGUI loseScoreLine;
        [SerializeField] Button retryButton;
        [SerializeField] TextMeshProUGUI retryButtonLabel;
        [SerializeField] Image loseOverlay;
        [SerializeField] ParticleSystem loseFallPrefab;
        [SerializeField] Transform loseParticleAnchor;

        Coroutine _running;
        bool _loadingLoseScene;
        Coroutine _goalBannerRoutine;

        void OnEnable()
        {
            if (gameManager == null) gameManager = GameManager.Instance;
            if (gameManager != null) gameManager.OnGoalReached += HandleGoalReached;
        }

        void OnDisable()
        {
            if (gameManager != null) gameManager.OnGoalReached -= HandleGoalReached;
            if (_running != null) StopCoroutine(_running);
            if (_goalBannerRoutine != null) StopCoroutine(_goalBannerRoutine);
        }

        /// <summary>Victoria: fanfarria 1.5s y carga de escena.</summary>
        public void TriggerWin()
        {
            if (_running != null) return;
            if (losePanelRoot != null) losePanelRoot.SetActive(false);
            _running = StartCoroutine(WinRoutine());
        }

        IEnumerator WinRoutine()
        {
            Debug.Log("Victoria cooperativa: iniciando fanfarria.");
            if (confettiPrefab != null)
            {
                if (confettiPointP1 != null) SpawnConfetti(confettiPointP1.position);
                if (confettiPointP2 != null) SpawnConfetti(confettiPointP2.position);
            }
            GameObject banner = null;
            if (victoryBannerPrefab != null && victoryBannerParent != null)
            {
                banner = Instantiate(victoryBannerPrefab, victoryBannerParent);
                var tmp = banner.GetComponent<TextMeshProUGUI>();
                if (tmp != null) { tmp.text = "¡VICTORIA!"; tmp.fontStyle = FontStyles.Bold; tmp.color = Color.yellow; }
                float t = 0f;
                while (t < 0.35f) { t += Time.deltaTime; banner.transform.localScale = Vector3.one * Mathf.Lerp(0f, 1.1f, t / 0.35f); yield return null; }
            }
            float wait = 0f;
            while (wait < 1.5f) { wait += Time.deltaTime; yield return null; }
            if (banner != null) Destroy(banner);
            if (!string.IsNullOrEmpty(nextSceneName))
            {
                Debug.Log("Cargando escena siguiente: " + nextSceneName);
                SceneManager.LoadScene(nextSceneName);
            }
            _running = null;
        }

        void SpawnConfetti(Vector3 pos)
        {
            var ps = Instantiate(confettiPrefab, pos, Quaternion.identity);
            var m = ps.main;
            m.loop = true;
            ps.Play();
            Destroy(ps.gameObject, 2.2f);
        }

        /// <summary>Derrota: panel a pantalla completa con reinicio.</summary>
        public void TriggerLose(int finalSharedScore, bool goalReached, int sharedGoalScore)
        {
            if (losePanelRoot == null) { Debug.LogWarning("EndScreenManager: falta panel de derrota."); return; }
            _loadingLoseScene = false;
            losePanelRoot.SetActive(true);
            if (loseOverlay != null)
            {
                var c = loseOverlay.color; c.a = 0.75f; loseOverlay.color = c;
            }
            if (loseTitle != null)
            {
                loseTitle.text = goalReached
                    ? "¡Ganaron!"
                    : "No consiguieron llegar a los puntos requeridos.";
                loseTitle.transform.localScale = Vector3.zero;
                StartCoroutine(BounceIn(loseTitle.transform));
            }
            if (loseScoreLine != null)
            {
                loseScoreLine.text = "Puntaje final: " + finalSharedScore + " / " + sharedGoalScore;
            }
            if (retryButtonLabel != null) retryButtonLabel.text = "Volver";
            if (retryButton != null)
            {
                retryButton.onClick.RemoveAllListeners();
                retryButton.onClick.AddListener(LoadLoseReturnScene);
            }
            if (loseFallPrefab != null && loseParticleAnchor != null)
            {
                var ps = Instantiate(loseFallPrefab, loseParticleAnchor.position, Quaternion.identity);
                var main = ps.main; main.loop = true; ps.Play();
            }
            Debug.Log("Derrota mostrada. Puntaje: " + finalSharedScore);
            StartCoroutine(LoadLoseReturnSceneAfterDelay());
        }

        void HandleGoalReached()
        {
            if (_goalBannerRoutine != null) StopCoroutine(_goalBannerRoutine);
            _goalBannerRoutine = StartCoroutine(GoalReachedBannerRoutine());
        }

        IEnumerator GoalReachedBannerRoutine()
        {
            if (victoryBannerPrefab == null || victoryBannerParent == null) yield break;
            var banner = Instantiate(victoryBannerPrefab, victoryBannerParent);
            var tmp = banner.GetComponent<TextMeshProUGUI>();
            if (tmp != null)
            {
                tmp.text = "¡Ganaron! Meta alcanzada";
                tmp.fontStyle = FontStyles.Bold;
                tmp.color = Color.yellow;
            }

            float t = 0f;
            while (t < 1.5f)
            {
                t += Time.deltaTime;
                yield return null;
            }

            if (banner != null) Destroy(banner);
            _goalBannerRoutine = null;
        }

        IEnumerator LoadLoseReturnSceneAfterDelay()
        {
            float wait = Mathf.Max(0f, loseReturnDelaySeconds);
            while (wait > 0f)
            {
                wait -= Time.deltaTime;
                yield return null;
            }
            LoadLoseReturnScene();
        }

        void LoadLoseReturnScene()
        {
            if (_loadingLoseScene) return;
            _loadingLoseScene = true;
            string target = string.IsNullOrWhiteSpace(loseReturnSceneName) ? nextSceneName : loseReturnSceneName;
            if (string.IsNullOrWhiteSpace(target))
            {
                Debug.LogWarning("EndScreenManager: no hay escena de retorno configurada.");
                _loadingLoseScene = false;
                return;
            }
            Debug.Log("Cargando escena de retorno tras derrota: " + target);
            SceneManager.LoadScene(target);
        }

        IEnumerator BounceIn(Transform tr)
        {
            float t = 0f;
            while (t < 0.4f)
            {
                t += Time.deltaTime;
                float e = 1f - Mathf.Pow(1f - t / 0.4f, 2f);
                float w = Mathf.Sin(e * Mathf.PI);
                tr.localScale = Vector3.one * (Mathf.Lerp(0f, 1.05f, e) + w * 0.08f);
                yield return null;
            }
            tr.localScale = Vector3.one;
        }
    }
}

// ---- INSTRUCCIONES DE CONFIGURACIÓN ----
// 1) Coloca EndScreenManager en el Canvas overlay. Rellena Next Scene Name (Inspector).
// 2) Confetti: prefab con loop; puntos hijos en centros de tableros P1/P2.
// 3) Victoria: prefab TMP "¡VICTORIA!" bajo Banner Parent; se destruye al cargar escena.
// 4) Derrota: Panel raíz inactivo al inicio; Overlay Image negro; botón TMP "Inténtenlo de nuevo".
// 5) LoseFall: prefab emisor continuo oscuro padre en ancla superior del panel.
