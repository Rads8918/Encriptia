using CoopSplitTetris;
using UnityEngine;

namespace TetrisCoopPuzzle.Effects
{
    /// <summary>Racha de líneas consecutivas por jugador y bonificaciones.</summary>
    public class ComboTracker : MonoBehaviour
    {
        public static ComboTracker Instance { get; private set; }

        [SerializeField] GameManager gameManager;
        [SerializeField] ScoreAnimator scoreAnimator;

        int _comboP1, _comboP2;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        void OnDestroy() { if (Instance == this) Instance = null; }

        /// <summary>Registra un bloqueo: actualiza combo y otorga bonus si aplica.</summary>
        public void RegisterLock(int linesCleared, PlayerIndex player, Vector3 boardCenterWorld)
        {
            if (gameManager == null || gameManager.GameEnded) return;
            if (player == PlayerIndex.Player1) Apply(ref _comboP1, linesCleared, player, boardCenterWorld);
            else Apply(ref _comboP2, linesCleared, player, boardCenterWorld);
        }

        void Apply(ref int combo, int linesCleared, PlayerIndex player, Vector3 worldPos)
        {
            if (linesCleared >= 1)
            {
                combo++;
                if (combo >= 2)
                {
                    int bonus = combo switch { 2 => 150, 3 => 300, 4 => 500, _ => 800 };
                    gameManager.AddComboBonus(bonus, player);
                    scoreAnimator?.ShowComboEffect(combo, worldPos);
                    Debug.Log("Combo detectado: x" + combo + " bonus +" + bonus + " para " + player);
                }
            }
            else combo = 0;
        }

        /// <summary>Reinicia rachas (nueva partida).</summary>
        public void ResetCombos()
        {
            _comboP1 = _comboP2 = 0;
            Debug.Log("Combos reiniciados.");
        }
    }
}

// ---- INSTRUCCIONES DE CONFIGURACIÓN ----
// 1) Crea "ComboTracker" en la escena (junto al GameManager) y asigna GameManager + ScoreAnimator.
// 2) Piece llamará RegisterLock tras ClearLines; asegúrate de que el centro del tablero sea world-space correcto.
// 3) Bonificaciones se suman vía GameManager.AddComboBonus (implementado en GameManager).
// 4) ResetCombos al cargar escena o pulsar reinicio (opcional desde EndScreenManager).
// 5) Si no hay ScoreAnimator, el combo solo suma puntos sin popup visual.
