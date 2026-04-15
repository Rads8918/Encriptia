using UnityEngine;
using UnityEngine.Tilemaps;

namespace CoopSplitTetris
{
    /// <summary>Genera piezas aleatorias, vista "siguiente" y game over si el spawn está bloqueado.</summary>
    public class PieceSpawner : MonoBehaviour
    {
        [SerializeField] TetrominoData data;
        [SerializeField] Board board;
        [SerializeField] Piece piece;
        [SerializeField] Tilemap nextTilemap;
        [SerializeField] Vector2Int previewOrigin = new(0, 0);

        int _nextType;
        bool _started;

        public TetrominoData Data => data;
        public Board BoardRef => board;

        void AutoAssignReferences()
        {
            if (piece == null) piece = GetComponentInParent<Piece>() ?? GetComponentInChildren<Piece>(true);
            if (board == null) board = GetComponentInParent<Board>() ?? GetComponentInChildren<Board>(true);
            if (data == null && piece != null) data = piece.GetConfiguredData();
        }

        bool HasRequiredReferences(bool logErrors)
        {
            bool ok = true;
            if (data == null) { ok = false; if (logErrors) Debug.LogError("[PieceSpawner] Missing TetrominoData reference.", this); }
            if (board == null) { ok = false; if (logErrors) Debug.LogError("[PieceSpawner] Missing Board reference.", this); }
            if (piece == null) { ok = false; if (logErrors) Debug.LogError("[PieceSpawner] Missing Piece reference.", this); }
            return ok;
        }

        void Awake()
        {
            AutoAssignReferences();
            if (!HasRequiredReferences(true)) return;
            if (data.PieceCount > 0) _nextType = Random.Range(0, data.PieceCount);
        }

        void Start()
        {
            if (!HasRequiredReferences(true)) return;
            piece.ConfigurePlayer(board.Owner);
            if (!_started) { _started = true; SpawnNext(); }
        }

        /// <summary>Encola la siguiente pieza tras un bloqueo.</summary>
        public void SpawnNext()
        {
            if (GameManager.Instance != null && GameManager.Instance.GameEnded) return;
            if (!HasRequiredReferences(true) || data.PieceCount <= 0) return;
            int spawn = _nextType;
            _nextType = Random.Range(0, data.PieceCount);
            DrawPreview(_nextType);
            piece.Spawn(spawn);
        }

        /// <summary>Marca derrota cooperativa si el tablero no puede recibir pieza.</summary>
        public void TriggerGameOver()
        {
            if (board == null)
            {
                Debug.LogError("[PieceSpawner] Cannot trigger game over: missing Board reference.", this);
                return;
            }
            if (GameManager.Instance != null) GameManager.Instance.NotifyGameOver(board.Owner);
        }

        void DrawPreview(int type)
        {
            if (nextTilemap == null) return;
            nextTilemap.ClearAllTiles();
            data.GetVisuals(type, out var tile, out var color);
            if (tile == null) return;
            var cells = data.GetCells(type, 0);
            int minX = int.MaxValue, minY = int.MaxValue;
            foreach (var c in cells) { minX = Mathf.Min(minX, c.x); minY = Mathf.Min(minY, c.y); }
            foreach (var c in cells)
            {
                var p = new Vector3Int(previewOrigin.x + (c.x - minX), previewOrigin.y + (c.y - minY), 0);
                nextTilemap.SetTile(p, tile);
                nextTilemap.SetTileFlags(p, TileFlags.None);
                nextTilemap.SetColor(p, color);
            }
        }
    }
}

// ---- INSTRUCCIONES DE CONFIGURACIÓN (ESPAÑOL) ----
// 1) GameObject "Spawner" bajo la jerarquía del jugador: añade PieceSpawner.
// 2) Asigna TetrominoData, Board (mismo lado), Piece (mismo lado), Tilemap pequeño para "Next" (Grid aparte o hijo UI-world).
// 3) Preview Origin ajusta la esquina inferior-izquierda del mini tablero 4x4 de preview.
// 4) Start llama ConfigurePlayer con Board.Owner y el primer SpawnNext.
// 5) Si spawn inicial inválido, Piece llama TriggerGameOver → GameManager muestra derrota.
