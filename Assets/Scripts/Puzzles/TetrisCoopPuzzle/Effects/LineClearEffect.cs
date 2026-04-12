using System.Collections;
using System.Collections.Generic;
using CoopSplitTetris;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

namespace TetrisCoopPuzzle.Effects
{
    /// <summary>Destellos, partículas y sacudidas al limpiar líneas.</summary>
    public partial class LineClearEffect : MonoBehaviour
    {
        public static LineClearEffect Instance { get; private set; }

        [SerializeField] GameObject lineFlashPrefab;
        [SerializeField] ParticleSystem lineClearParticlesPrefab;
        [SerializeField] ParticleSystem tetrisParticlesPrefab;
        [SerializeField] Image fullScreenFlashImage;
        [SerializeField] GameObject tetrisTextPrefab;
        [SerializeField] RectTransform tetrisTextParent;
        [SerializeField] Canvas overlayCanvas;
        [SerializeField] AudioSource audioSource;
        [SerializeField] AudioClip tetrisSfx;
        [SerializeField] Camera[] shakeCameras;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            if (fullScreenFlashImage != null) fullScreenFlashImage.gameObject.SetActive(false);
        }

        void OnDestroy() { if (Instance == this) Instance = null; }

        void OnDisable() => StopAllCoroutines();

        /// <summary>Efectos visuales por filas eliminadas.</summary>
        public void PlayLineClear(int linesCleared, List<int> clearedRowIndices, Tilemap boardTilemap, List<Color> rowColors)
        {
            if (linesCleared <= 0 || boardTilemap == null) return;
            StartCoroutine(RunLineClear(linesCleared, clearedRowIndices, boardTilemap, rowColors));
        }
    }
}

// ---- INSTRUCCIONES DE CONFIGURACIÓN ----
// 1) Coloca LineClearEffect en un GameObject raíz "FX". Asigna prefabs de flash, partículas y cámaras (P1 y P2).
// 2) Full Screen Flash: Image a pantalla completa en Canvas Overlay, color blanco, alpha 0, desactivada al inicio.
// 3) Tetris Text: prefab TMP bajo Tetris Text Parent; Tetris partial lo activa y anima.
// 4) Audio Source + clip Tetris opcional. Partículas: ver carpeta Art/Particles/TetrisCoopPuzzle.
// 5) Piece debe llamar Instance.PlayLineClear tras Board.ClearLines con listas de filas y colores.
