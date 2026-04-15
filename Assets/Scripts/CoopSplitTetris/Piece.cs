using System.Collections;
using TetrisCoopPuzzle.Effects;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

namespace CoopSplitTetris
{
    /// <summary>Pieza activa de un jugador: input, gravedad y bloqueo.</summary>
    public class Piece : MonoBehaviour
    {
        [SerializeField] Tilemap activeTilemap;
        [SerializeField] Board board;
        [SerializeField] Ghost ghost;
        [SerializeField] TetrominoData data;
        [SerializeField] PieceSpawner spawner;
        [SerializeField] Vector2Int spawnPosition = new(3, 16);

        PlayerIndex _player;
        int _type, _rot;
        Vector2Int _pos;
        Tile _tile;
        Color _color;
        Coroutine _grav;
        bool _alive;

        void Awake()
        {
            if (activeTilemap == null) TryGetComponent(out activeTilemap);
            if (spawner == null) spawner = GetComponentInParent<PieceSpawner>() ?? GetComponentInChildren<PieceSpawner>(true);
            if (board == null) board = spawner != null ? spawner.BoardRef : GetComponentInParent<Board>();
            if (ghost == null) ghost = GetComponentInParent<Ghost>() ?? GetComponentInChildren<Ghost>(true);
            if (data == null) data = spawner != null ? spawner.Data : null;
        }

        bool HasRequiredReferences(bool logErrors)
        {
            bool ok = true;
            if (activeTilemap == null) { ok = false; if (logErrors) Debug.LogError("[Piece] Missing Active Tilemap reference.", this); }
            if (board == null) { ok = false; if (logErrors) Debug.LogError("[Piece] Missing Board reference.", this); }
            if (data == null) { ok = false; if (logErrors) Debug.LogError("[Piece] Missing TetrominoData reference.", this); }
            if (spawner == null) { ok = false; if (logErrors) Debug.LogError("[Piece] Missing PieceSpawner reference.", this); }
            return ok;
        }

        /// <summary>Inicializa el jugador dueño (Unity no usa ctor en MonoBehaviour).</summary>
        public void ConfigurePlayer(PlayerIndex p) => _player = p;

        /// <summary>Devuelve el TetrominoData configurado en este Piece.</summary>
        public TetrominoData GetConfiguredData() => data;

        /// <summary>Arranca una nueva pieza del tipo indicado.</summary>
        public void Spawn(int pieceType)
        {
            if (!HasRequiredReferences(true))
            {
                _alive = false;
                return;
            }

            if (_grav != null) StopCoroutine(_grav);
            _type = pieceType;
            _rot = 0;
            _pos = spawnPosition;
            data.GetVisuals(_type, out _tile, out _color);
            if (!board.IsValidPosition(_pos, Cells())) { _alive = false; spawner?.TriggerGameOver(); return; }
            _alive = true;
            Redraw();
            _grav = StartCoroutine(GravityLoop());
        }

        IEnumerator GravityLoop()
        {
            while (_alive && (GameManager.Instance == null || !GameManager.Instance.GameEnded))
            {
                float d = GameManager.Instance != null ? GameManager.Instance.GetGravityStepDelay() : 1f;
                yield return new WaitForSeconds(d);
                if (!_alive || (GameManager.Instance != null && GameManager.Instance.GameEnded)) yield break;
                TryStepDown();
            }
        }

        void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.GameEnded) return;
            if (!_alive) return;
            var kb = Keyboard.current;
            if (kb == null) return;
            if (_player == PlayerIndex.Player1) HandleP1(kb); else HandleP2(kb);
            Redraw();
        }

        void HandleP1(Keyboard kb)
        {
            if (kb.aKey.wasPressedThisFrame) TryMove(Vector2Int.left);
            if (kb.dKey.wasPressedThisFrame) TryMove(Vector2Int.right);
            if (kb.sKey.wasPressedThisFrame && TryMove(Vector2Int.down))
                GameManager.Instance?.AddPieceScore(1, _player);
            if (kb.wKey.wasPressedThisFrame) TryRotate();
            if (kb.leftShiftKey.wasPressedThisFrame) HardDrop();
        }

        void HandleP2(Keyboard kb)
        {
            if (kb.leftArrowKey.wasPressedThisFrame) TryMove(Vector2Int.left);
            if (kb.rightArrowKey.wasPressedThisFrame) TryMove(Vector2Int.right);
            if (kb.downArrowKey.wasPressedThisFrame && TryMove(Vector2Int.down))
                GameManager.Instance?.AddPieceScore(1, _player);
            if (kb.upArrowKey.wasPressedThisFrame) TryRotate();
            if (kb.rightCtrlKey.wasPressedThisFrame) HardDrop();
        }

        bool TryMove(Vector2Int d)
        {
            var n = _pos + d;
            if (!board.IsValidPosition(n, Cells())) return false;
            _pos = n;
            return true;
        }

        void TryStepDown()
        {
            if (TryMove(Vector2Int.down)) return;
            Lock();
        }

        void TryRotate()
        {
            int nr = (_rot + 1) % 4;
            var old = _rot;
            _rot = nr;
            if (board.IsValidPosition(_pos, Cells())) return;
            foreach (int dx in new[] { -1, 1, -2, 2 })
            {
                if (board.IsValidPosition(_pos + new Vector2Int(dx, 0), Cells())) { _pos += new Vector2Int(dx, 0); return; }
            }
            _rot = old;
        }

        void HardDrop()
        {
            int cells = 0;
            while (TryMove(Vector2Int.down)) cells++;
            GameManager.Instance?.AddPieceScore(cells * 2, _player);
            Lock();
        }

        Vector2Int[] Cells() => data.GetCells(_type, _rot);

        void Redraw()
        {
            activeTilemap.ClearAllTiles();
            foreach (var c in Cells())
            {
                var p = new Vector3Int(_pos.x + c.x, _pos.y + c.y, 0);
                activeTilemap.SetTile(p, _tile);
                activeTilemap.SetTileFlags(p, TileFlags.None);
                activeTilemap.SetColor(p, _color);
            }
            ghost?.Draw(_pos, Cells(), _tile, _color);
        }

        void Lock()
        {
            if (!_alive) return;
            _alive = false;
            if (_grav != null) { StopCoroutine(_grav); _grav = null; }
            ghost?.Clear();
            activeTilemap.ClearAllTiles();
            board.LockPiece(_pos, Cells(), _tile, _color);
            int lines = board.ClearLines(out var clearedRows, out var rowColors);
            if (lines > 0)
            {
                GameManager.Instance?.AddLineClearScore(lines, _player);
                LineClearEffect.Instance?.PlayLineClear(lines, clearedRows, board.Tilemap, rowColors);
            }
            else GameManager.Instance?.AddPieceScore(10, _player);
            Vector3 center = board.Tilemap.GetCellCenterWorld(new Vector3Int(Board.Width / 2, Board.Height / 2, 0));
            ComboTracker.Instance?.RegisterLock(lines, _player, center);
            if (GameManager.Instance == null || !GameManager.Instance.GameEnded) spawner?.SpawnNext();
        }

        /// <summary>Fuerza bloqueo (por si otro sistema lo necesita).</summary>
        public void ForceLock() => Lock();
    }
}

// ---- INSTRUCCIONES DE CONFIGURACIÓN (ESPAÑOL) ----
// 1) Hijo del Grid: Tilemap "Active" con orden por encima del Board. Asigna a Active Tilemap.
// 2) Arrastra Board, Ghost, TetrominoData, PieceSpawner. Spawn Position ~ (3,16) según tu arte.
// 3) En PieceSpawner o al instanciar, llama ConfigurePlayer(Player1/Player2) antes del primer Spawn.
// 4) Input: nuevo Input System activo; teclas según jugador (A/D/S/W/Shift y flechas/Ctrl derecho).
// 5) La pieza debe compartir Grid y Cell Size con Board/Ghost para alineación pixel-perfect.
