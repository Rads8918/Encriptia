using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace CoopSplitTetris
{
    /// <summary>Tablero 10x20 con Tilemap, bordes y validación de piezas.</summary>
    public class Board : MonoBehaviour
    {
        public const int Width = 10;
        public const int Height = 20;

        [SerializeField] Tilemap tilemap;
        [SerializeField] TileBase borderTile;
        [SerializeField] PlayerIndex owner;

        /// <summary>Tilemap de celdas bloqueadas.</summary>
        public Tilemap Tilemap => tilemap;

        /// <summary>Jugador asociado a este tablero.</summary>
        public PlayerIndex Owner => owner;

        void Start() => DrawBorder();

        /// <summary>Dibuja el marco alrededor del área de juego.</summary>
        public void DrawBorder()
        {
            if (tilemap == null || borderTile == null) return;
            for (int x = -1; x <= Width; x++)
            {
                tilemap.SetTile(new Vector3Int(x, -1, 0), borderTile);
                tilemap.SetTile(new Vector3Int(x, Height, 0), borderTile);
            }
            for (int y = 0; y < Height; y++)
            {
                tilemap.SetTile(new Vector3Int(-1, y, 0), borderTile);
                tilemap.SetTile(new Vector3Int(Width, y, 0), borderTile);
            }
        }

        /// <summary>Comprueba si todas las celdas están libres y dentro del tablero.</summary>
        public bool IsValidPosition(Vector2Int origin, Vector2Int[] cells)
        {
            foreach (var c in cells)
            {
                var w = origin + c;
                if (w.x < 0 || w.x >= Width || w.y < 0 || w.y >= Height) return false;
                if (tilemap.HasTile(new Vector3Int(w.x, w.y, 0))) return false;
            }
            return true;
        }

        /// <summary>Fija la pieza en el tilemap con el tile y color dados.</summary>
        public void LockPiece(Vector2Int origin, Vector2Int[] cells, Tile tile, Color color)
        {
            foreach (var c in cells)
            {
                var p = new Vector3Int(origin.x + c.x, origin.y + c.y, 0);
                tilemap.SetTile(p, tile);
                tilemap.SetTileFlags(p, TileFlags.None);
                tilemap.SetColor(p, color);
            }
        }

        /// <summary>Elimina líneas completas; filas y colores promedio antes de borrar (para FX).</summary>
        public int ClearLines(out List<int> clearedRows, out List<Color> rowColors)
        {
            clearedRows = new List<int>();
            rowColors = new List<Color>();
            for (int y = 0; y < Height; y++)
            {
                if (!IsRowFull(y)) continue;
                clearedRows.Add(y);
                rowColors.Add(AverageRowColor(y));
            }
            if (clearedRows.Count == 0) return 0;
            int total = 0;
            int yy = 0;
            while (yy < Height)
            {
                if (!IsRowFull(yy)) { yy++; continue; }
                total++;
                for (int r = yy; r < Height - 1; r++) CopyRowDown(r + 1, r);
                ClearRow(Height - 1);
            }
            return total;
        }

        /// <summary>Color medio de las celdas de una fila de juego.</summary>
        public Color AverageRowColor(int y)
        {
            Color acc = Color.black;
            int n = 0;
            for (int x = 0; x < Width; x++)
            {
                var p = new Vector3Int(x, y, 0);
                if (!tilemap.HasTile(p)) continue;
                acc += tilemap.GetColor(p);
                n++;
            }
            return n > 0 ? acc / n : Color.white;
        }

        /// <summary>Tintado uniforme de las celdas del borde del tablero.</summary>
        public void ApplyBorderTint(Color color)
        {
            if (tilemap == null) return;
            for (int x = -1; x <= Width; x++)
            {
                TintIfTile(x, -1, color);
                TintIfTile(x, Height, color);
            }
            for (int y = 0; y < Height; y++)
            {
                TintIfTile(-1, y, color);
                TintIfTile(Width, y, color);
            }
        }

        void TintIfTile(int x, int y, Color color)
        {
            var p = new Vector3Int(x, y, 0);
            if (tilemap.HasTile(p)) tilemap.SetColor(p, color);
        }

        bool IsRowFull(int y)
        {
            for (int x = 0; x < Width; x++)
                if (!tilemap.HasTile(new Vector3Int(x, y, 0))) return false;
            return true;
        }

        void ClearRow(int y)
        {
            for (int x = 0; x < Width; x++) tilemap.SetTile(new Vector3Int(x, y, 0), null);
        }

        void CopyRowDown(int fromY, int toY)
        {
            for (int x = 0; x < Width; x++)
            {
                var a = new Vector3Int(x, fromY, 0);
                var b = new Vector3Int(x, toY, 0);
                tilemap.SetTile(b, tilemap.GetTile(a));
                tilemap.SetTileFlags(b, TileFlags.None);
                tilemap.SetColor(b, tilemap.GetColor(a));
            }
        }
    }
}

// ---- INSTRUCCIONES DE CONFIGURACIÓN (ESPAÑOL) ----
// 1) Bajo el Grid del jugador, hijo "Board": añade Tilemap (Renderer Sorting Layer del tablero).
// 2) Asigna "Tilemap" al campo Tilemap. Crea un Tile (border) y asígnalo a Border Tile.
// 3) Owner: Player1 o Player2 según el lado de pantalla.
// 4) Layer del GameObject: usa la capa de culling de la cámara de ese jugador (ej. BoardP1).
// 5) ApplyBorderTint lo usa LevelUpEffect; el borde debe ser el mismo Tilemap con celdas ya colocadas en DrawBorder.
