using UnityEngine;
using UnityEngine.Tilemaps;

namespace CoopSplitTetris
{
    /// <summary>Fantasma de la pieza activa sobre su propio Tilemap.</summary>
    public class Ghost : MonoBehaviour
    {
        [SerializeField] Tilemap ghostTilemap;
        [SerializeField] Board board;
        [SerializeField] float alpha = 0.35f;

        /// <summary>Limpia el tilemap fantasma.</summary>
        public void Clear()
        {
            if (ghostTilemap != null) ghostTilemap.ClearAllTiles();
        }

        /// <summary>Dibuja la sombra en la caída más baja válida.</summary>
        public void Draw(Vector2Int origin, Vector2Int[] cells, Tile tile, Color tint)
        {
            if (ghostTilemap == null || board == null || tile == null) return;
            ghostTilemap.ClearAllTiles();
            var drop = origin;
            while (board.IsValidPosition(drop + Vector2Int.down, cells)) drop += Vector2Int.down;
            var c = tint; c.a = alpha;
            foreach (var off in cells)
            {
                var p = new Vector3Int(drop.x + off.x, drop.y + off.y, 0);
                ghostTilemap.SetTile(p, tile);
                ghostTilemap.SetTileFlags(p, TileFlags.None);
                ghostTilemap.SetColor(p, c);
            }
        }
    }
}

// ---- INSTRUCCIONES DE CONFIGURACIÓN (ESPAÑOL) ----
// 1) Hijo del mismo Grid que el Board: crea Tilemap "Ghost" encima del Board (Order in Layer mayor).
// 2) Asigna ese Tilemap al campo Ghost Tilemap. Board al campo Board.
// 3) Misma capa de sorting/culling que el tablero del jugador para que la cámara lo vea.
// 4) El componente Ghost va en el mismo GameObject que el Tilemap fantasma o en un padre común.
// 5) Alpha controla transparencia del fantasma (0.35 por defecto).
