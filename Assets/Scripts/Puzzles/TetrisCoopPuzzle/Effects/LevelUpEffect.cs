using System.Collections;
using System.Collections.Generic;
using CoopSplitTetris;
using UnityEngine;

namespace TetrisCoopPuzzle.Effects
{
    /// <summary>Presentación de subida de nivel y retraso de gravedad.</summary>
    public partial class LevelUpEffect : MonoBehaviour
    {
        public static LevelUpEffect Instance { get; private set; }

        [SerializeField] GameManager gameManager;
        [SerializeField] Board[] boards = new Board[2];
        [SerializeField] ParticleSystem levelUpRingPrefab;
        [SerializeField] RectTransform bannerParent;
        [SerializeField] GameObject bannerPrefab;
        [SerializeField] Canvas overlayCanvas;

        readonly Queue<int> _queue = new();
        bool _busy;
        Color _lastAccent = new(0.4f, 0.8f, 1f);

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        void OnDestroy() { if (Instance == this) Instance = null; }

        void OnEnable()
        {
            if (gameManager != null) gameManager.OnLevelChanged += Enqueue;
        }

        void OnDisable()
        {
            if (gameManager != null) gameManager.OnLevelChanged -= Enqueue;
            StopAllCoroutines();
        }

        void Enqueue(int level)
        {
            _queue.Enqueue(level);
            if (!_busy) StartCoroutine(ProcessQueue());
        }

        Color AccentForLevel(int level)
        {
            Color[] c =
            {
                new(0.3f, 0.9f, 1f), new(0.4f, 1f, 0.5f), new(1f, 0.95f, 0.3f),
                new(1f, 0.55f, 0.2f), new(1f, 0.35f, 0.9f), new(0.6f, 0.45f, 1f),
                new(1f, 0.35f, 0.35f), new(0.85f, 0.85f, 1f), new(0.5f, 1f, 0.85f), new(1f, 0.8f, 0.4f)
            };
            return c[Mathf.Clamp(level - 1, 0, c.Length - 1)];
        }
    }
}

// ---- INSTRUCCIONES DE CONFIGURACIÓN ----
// 1) Coloca LevelUpEffect en escena; asigna GameManager y los dos Board (P1 y P2).
// 2) Banner prefab: TextMeshProUGUI "¡NIVEL X!" centrado arriba del canvas overlay.
// 3) LevelUpRingPrefab: burst radial en el centro de pantalla (ver carpeta de partículas).
// 4) Overlay Canvas con sort order alto sobre split-screen.
// 5) La gravedad real se confirma vía GameManager.CommitGravityLevel al finalizar la animación.
