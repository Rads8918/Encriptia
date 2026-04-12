using UnityEngine;
using UnityEngine.Tilemaps;

namespace CoopSplitTetris
{
    /// <summary>Catálogo de las 7 piezas: offsets por rotación, tile y color.</summary>
    [CreateAssetMenu(fileName = "TetrominoData", menuName = "Coop Tetris/Tetromino Data", order = 0)]
    public class TetrominoData : ScriptableObject
    {
        [System.Serializable]
        public class PieceEntry
        {
            public Tile cellTile;
            public Color tint = Color.white;
            public Vector2Int[] rot0 = new Vector2Int[4];
            public Vector2Int[] rot1 = new Vector2Int[4];
            public Vector2Int[] rot2 = new Vector2Int[4];
            public Vector2Int[] rot3 = new Vector2Int[4];
        }

        [SerializeField] PieceEntry[] pieces = new PieceEntry[7];

        /// <summary>Obtiene los 4 offsets de celdas para una pieza y rotación (0–3).</summary>
        public Vector2Int[] GetCells(int pieceIndex, int rotation)
        {
            rotation = ((rotation % 4) + 4) % 4;
            var p = pieces[Mathf.Clamp(pieceIndex, 0, pieces.Length - 1)];
            return rotation switch { 0 => p.rot0, 1 => p.rot1, 2 => p.rot2, _ => p.rot3 };
        }

        /// <summary>Tile y color de la pieza indicada.</summary>
        public void GetVisuals(int pieceIndex, out Tile tile, out Color color)
        {
            var p = pieces[Mathf.Clamp(pieceIndex, 0, pieces.Length - 1)];
            tile = p.cellTile;
            color = p.tint;
        }

        /// <summary>Número de tipos de pieza definidos.</summary>
        public int PieceCount => pieces != null ? pieces.Length : 0;

        private void Reset() => FillStandardTetrominoes();

        /// <summary>Rellena offsets SRS simplificados para I,O,T,S,Z,J,L (editor).</summary>
        public void FillStandardTetrominoes()
        {
            if (pieces == null || pieces.Length < 7) pieces = new PieceEntry[7];
            for (int i = 0; i < 7; i++) if (pieces[i] == null) pieces[i] = new PieceEntry();
            SetI(0); SetO(1); SetT(2); SetS(3); SetZ(4); SetJ(5); SetL(6);
        }

        private static void Copy4(Vector2Int[] a, Vector2Int x0, Vector2Int x1, Vector2Int x2, Vector2Int x3)
        {
            a[0] = x0; a[1] = x1; a[2] = x2; a[3] = x3;
        }

        private void SetI(int i)
        {
            var p = pieces[i]; p.tint = new Color(0.3f, 0.9f, 1f);
            Copy4(p.rot0, new(-1, 0), new(0, 0), new(1, 0), new(2, 0));
            Copy4(p.rot1, new(1, -1), new(1, 0), new(1, 1), new(1, 2));
            Copy4(p.rot2, new(-1, 1), new(0, 1), new(1, 1), new(2, 1));
            Copy4(p.rot3, new(0, -1), new(0, 0), new(0, 1), new(0, 2));
        }

        private void SetO(int i)
        {
            var p = pieces[i]; p.tint = new Color(1f, 0.95f, 0.2f);
            Copy4(p.rot0, new(0, 0), new(1, 0), new(0, 1), new(1, 1));
            p.rot1 = (Vector2Int[])p.rot0.Clone(); p.rot2 = (Vector2Int[])p.rot0.Clone(); p.rot3 = (Vector2Int[])p.rot0.Clone();
        }

        private void SetT(int i)
        {
            var p = pieces[i]; p.tint = new Color(0.7f, 0.3f, 0.9f);
            Copy4(p.rot0, new(0, 0), new(-1, 0), new(1, 0), new(0, 1));
            Copy4(p.rot1, new(0, 0), new(0, 1), new(0, -1), new(1, 0));
            Copy4(p.rot2, new(0, 0), new(-1, 0), new(1, 0), new(0, -1));
            Copy4(p.rot3, new(0, 0), new(0, 1), new(0, -1), new(-1, 0));
        }

        private void SetS(int i)
        {
            var p = pieces[i]; p.tint = new Color(0.3f, 0.9f, 0.35f);
            Copy4(p.rot0, new(0, 0), new(1, 0), new(-1, 1), new(0, 1));
            Copy4(p.rot1, new(0, 0), new(0, 1), new(1, 0), new(1, -1));
            Copy4(p.rot2, new(0, 0), new(1, 0), new(-1, 1), new(0, 1));
            Copy4(p.rot3, new(0, 0), new(0, 1), new(1, 0), new(1, -1));
        }

        private void SetZ(int i)
        {
            var p = pieces[i]; p.tint = new Color(0.95f, 0.25f, 0.25f);
            Copy4(p.rot0, new(0, 0), new(-1, 0), new(0, 1), new(1, 1));
            Copy4(p.rot1, new(0, 0), new(0, -1), new(1, 0), new(1, 1));
            Copy4(p.rot2, new(0, 0), new(-1, 0), new(0, 1), new(1, 1));
            Copy4(p.rot3, new(0, 0), new(0, -1), new(1, 0), new(1, 1));
        }

        private void SetJ(int i)
        {
            var p = pieces[i]; p.tint = new Color(0.25f, 0.35f, 0.95f);
            Copy4(p.rot0, new(0, 0), new(-1, 0), new(1, 0), new(-1, 1));
            Copy4(p.rot1, new(0, 0), new(0, 1), new(0, -1), new(1, 1));
            Copy4(p.rot2, new(0, 0), new(-1, 0), new(1, 0), new(1, -1));
            Copy4(p.rot3, new(0, 0), new(0, 1), new(0, -1), new(-1, -1));
        }

        private void SetL(int i)
        {
            var p = pieces[i]; p.tint = new Color(1f, 0.55f, 0.15f);
            Copy4(p.rot0, new(0, 0), new(-1, 0), new(1, 0), new(1, 1));
            Copy4(p.rot1, new(0, 0), new(0, 1), new(0, -1), new(1, -1));
            Copy4(p.rot2, new(0, 0), new(-1, 0), new(1, 0), new(-1, -1));
            Copy4(p.rot3, new(0, 0), new(0, 1), new(0, -1), new(-1, 1));
        }
    }
}

// ---- INSTRUCCIONES DE CONFIGURACIÓN (ESPAÑOL) ----
// 1) Menú Assets > Create > Coop Tetris > Tetromino Data. Guárdalo en Assets (ej. Data/TetrominoData.asset).
// 2) Al crear el asset, Reset rellena I,O,T,S,Z,J,L. Asigna un Tile distinto por pieza en "Cell Tile" (sprites cuadrados) o uno compartido.
// 3) Ajusta "Tint" si quieres colores distintos; ya vienen tintes por defecto.
// 4) Arrastra este asset al campo "Data" de cada PieceSpawner en la escena.
// 5) Si rotaciones no cuadran con tu grid, edita los arrays rot0–rot3 de cada entrada en el Inspector.
