using System.Collections;
using System.Collections.Generic;
using CoopSplitTetris;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace TetrisCoopPuzzle.Effects
{
    public partial class LineClearEffect
    {
        IEnumerator RunLineClear(int lines, List<int> rows, Tilemap map, List<Color> colors)
        {
            float mult = lines >= 2 ? 1.35f : 1f;
            float spd = lines >= 2 ? 1.25f : 1f;
            for (int i = 0; i < rows.Count; i++)
            {
                int y = rows[i];
                Color tint = i < colors.Count ? colors[i] : Color.white;
                Vector3 center = map.CellToWorld(new Vector3Int(Board.Width / 2, y, 0)) + map.cellSize * 0.5f;
                if (lineFlashPrefab != null) StartCoroutine(FlashRow(map, y));
                EmitBurst(center, tint, 30, mult, spd);
            }
            if (lines == 3) StartCoroutine(ShakeRoutine(0.1f, 0.3f));
            if (lines >= 4) yield return StartCoroutine(TetrisRoutine(map, rows, colors));
            yield break;
        }

        IEnumerator FlashRow(Tilemap map, int rowY)
        {
            if (lineFlashPrefab == null) yield break;
            var go = Instantiate(lineFlashPrefab, map.transform);
            var pos = map.CellToWorld(new Vector3Int(0, rowY, 0));
            go.transform.position = pos + new Vector3(map.cellSize.x * Board.Width * 0.5f, map.cellSize.y * 0.5f, 0f);
            var sr = go.GetComponent<SpriteRenderer>();
            yield return new WaitForSeconds(0.1f);
            float t = 0f;
            while (t < 0.2f)
            {
                t += Time.deltaTime;
                if (sr != null)
                {
                    var c = sr.color;
                    c.a = Mathf.Lerp(1f, 0f, t / 0.2f);
                    sr.color = c;
                }
                yield return null;
            }
            Destroy(go);
        }

        void EmitBurst(Vector3 worldPos, Color tint, int count, float sizeMult, float speedMult)
        {
            if (lineClearParticlesPrefab == null) return;
            var ps = Instantiate(lineClearParticlesPrefab, worldPos, Quaternion.identity);
            var main = ps.main;
            main.startColor = new ParticleSystem.MinMaxGradient(tint);
            var sz = main.startSize;
            if (sz.mode == ParticleSystemCurveMode.Constant) sz.constant *= sizeMult;
            main.startSize = sz;
            var spd = main.startSpeed;
            if (spd.mode == ParticleSystemCurveMode.Constant) spd.constant *= speedMult;
            main.startSpeed = spd;
            ps.Emit(count);
            Destroy(ps.gameObject, 2f);
        }

        IEnumerator ShakeRoutine(float amp, float dur)
        {
            if (shakeCameras == null) yield break;
            var bases = new Vector3[shakeCameras.Length];
            for (int i = 0; i < shakeCameras.Length; i++) if (shakeCameras[i] != null) bases[i] = shakeCameras[i].transform.localPosition;
            float t = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                for (int i = 0; i < shakeCameras.Length; i++)
                {
                    if (shakeCameras[i] == null) continue;
                    shakeCameras[i].transform.localPosition = bases[i] + (Vector3)Random.insideUnitCircle * amp;
                }
                yield return null;
            }
            for (int i = 0; i < shakeCameras.Length; i++) if (shakeCameras[i] != null) shakeCameras[i].transform.localPosition = bases[i];
        }
    }
}

// ---- INSTRUCCIONES DE CONFIGURACIÓN ----
// 1) LineFlashPrefab: SpriteRenderer blanco, escala X = ancho tablero en unidades, Y = altura celda.
// 2) LineClearParticlesPrefab: módulo Burst o emisión por script; Start Lifetime ~0.8s; sin Play On Awake.
// 3) Shake: asigna ambas cámaras split; amplitud moderada para no marear.
// 4) Si no hay prefab de flash, solo se emiten partículas.
// 5) Tetris (4 líneas) se gestiona en LineClearEffect.TetrisPartial.
