using System;
using UnityEngine;
using TetrisCoopPuzzle.Effects;

namespace CoopSplitTetris
{
    public enum PlayerIndex { Player1, Player2 }

    /// <summary>Singleton: puntuación cooperativa compartida y estado de partida.</summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] int sharedGoalScore = 1500;
        [SerializeField] float baseStepDelay = 1f;
        [SerializeField] float timeLimitSeconds = 0f;
        [SerializeField] MergeScoreEffect mergeScoreEffect;
        [SerializeField] EndScreenManager endScreenManager;

        int _shared;
        int _p1;
        int _p2;
        int _snapSh;
        float _playTime;
        bool _ended;
        bool _goalReached;

        public int SharedScore => _shared;
        public int Player1Score => _p1;
        public int Player2Score => _p2;
        public int CurrentLevel => 1;
        public int WinTarget => sharedGoalScore;
        public bool GoalReached => _goalReached;
        public bool GameEnded => _ended;

        public event Action<int, int, int> OnScoresChanged;
        public event Action<int> OnLevelChanged;
        public event Action OnWin;
        public event Action OnLose;
        public event Action OnGoalReached;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        void Start()
        {
            SnapScores();
            Debug.Log("GameManager iniciado. Puntuación compartida lista.");
        }

        void Update()
        {
            if (_ended || timeLimitSeconds <= 0f) return;
            _playTime += Time.deltaTime;
            if (_playTime >= timeLimitSeconds && _shared < sharedGoalScore) NotifyTimeOut();
        }

        void OnDestroy() { if (Instance == this) Instance = null; }

        void SnapScores()
        {
            _snapSh = _shared;
        }

        void AfterScoreMutation(int p1Delta, int p2Delta)
        {
            int dSh = _shared - _snapSh;
            SnapScores();
            if (dSh > 0 && mergeScoreEffect != null) mergeScoreEffect.TriggerMerge(p1Delta, p2Delta, dSh);
        }

        /// <summary>Suma puntos al total compartido y al aporte del jugador (soft/hard drop, bloqueo sin líneas).</summary>
        public void AddPieceScore(int pts, PlayerIndex player)
        {
            if (_ended || pts <= 0) return;
            _shared += pts;
            if (player == PlayerIndex.Player1) _p1 += pts; else _p2 += pts;
            OnScoresChanged?.Invoke(_shared, _p1, _p2);
            CheckGoalReached();
            int p1Delta = player == PlayerIndex.Player1 ? pts : 0;
            int p2Delta = player == PlayerIndex.Player2 ? pts : 0;
            AfterScoreMutation(p1Delta, p2Delta);
        }

        /// <summary>Suma puntos compartidos por limpieza de líneas y al aporte del jugador.</summary>
        public void AddLineClearScore(int lines, PlayerIndex player)
        {
            if (_ended || lines <= 0) return;
            int pts = lines switch { 1 => 100, 2 => 300, 3 => 500, _ => 800 };
            _shared += pts;
            if (player == PlayerIndex.Player1) _p1 += pts; else _p2 += pts;
            OnScoresChanged?.Invoke(_shared, _p1, _p2);
            CheckGoalReached();
            int p1Delta = player == PlayerIndex.Player1 ? pts : 0;
            int p2Delta = player == PlayerIndex.Player2 ? pts : 0;
            AfterScoreMutation(p1Delta, p2Delta);
        }

        /// <summary>Bonificación de combo: suma al total compartido y al jugador que activa el combo.</summary>
        public void AddComboBonus(int bonus, PlayerIndex player)
        {
            if (_ended || bonus <= 0) return;
            _shared += bonus;
            if (player == PlayerIndex.Player1) _p1 += bonus; else _p2 += bonus;
            OnScoresChanged?.Invoke(_shared, _p1, _p2);
            CheckGoalReached();
            int p1Delta = player == PlayerIndex.Player1 ? bonus : 0;
            int p2Delta = player == PlayerIndex.Player2 ? bonus : 0;
            AfterScoreMutation(p1Delta, p2Delta);
            Debug.Log("Bonus combo aplicado: +" + bonus + " (jugador " + player + ").");
        }

        /// <summary>Retardo fijo de gravedad (sin progresión por nivel).</summary>
        public float GetGravityStepDelay() => Mathf.Max(0.02f, baseStepDelay);

        /// <summary>Compatibilidad con sistemas de nivel; no aplica cambios.</summary>
        public void CommitGravityLevel(int _) { }

        /// <summary>Compatibilidad con sistemas de nivel; no aplica cambios.</summary>
        public void LevelUp() { }

        /// <summary>Notifica game over en el tablero del jugador (derrota global).</summary>
        public void NotifyGameOver(PlayerIndex _)
        {
            if (_ended) return;
            _ended = true;
            if (endScreenManager != null) endScreenManager.TriggerLose(_shared, _goalReached, sharedGoalScore);
            OnLose?.Invoke();
        }

        void NotifyTimeOut()
        {
            if (_ended) return;
            _ended = true;
            Debug.Log("Tiempo agotado sin alcanzar el objetivo.");
            if (endScreenManager != null) endScreenManager.TriggerLose(_shared, _goalReached, sharedGoalScore);
            OnLose?.Invoke();
        }

        void CheckGoalReached()
        {
            if (_goalReached || sharedGoalScore <= 0 || _shared < sharedGoalScore) return;

            _goalReached = true;
            OnGoalReached?.Invoke();
            OnWin?.Invoke();
            Debug.Log("Meta cooperativa compartida alcanzada (" + sharedGoalScore + "). La partida continúa hasta game over.");
        }
    }
}

// ---- INSTRUCCIONES DE CONFIGURACIÓN (ESPAÑOL) ----
// 1) Asigna MergeScoreEffect y EndScreenManager en el Inspector. Time Limit = 0 desactiva el límite.
// 2) La gravedad usa _gravityLevel; LevelUpEffect llama CommitGravityLevel tras la animación.
// 3) Victoria: EndScreenManager carga Next Scene; si falta, se dispara OnWin (legacy).
// 4) Derrota: game over o tiempo; EndScreenManager muestra panel de reintento.
// 5) AddComboBonus suma el bonus al total compartido y a P1 y P2 (cooperativo).
// 6) Arrastra LevelUpEffect: si está vacío, la gravedad sube al instante; si no, CommitGravityLevel tras la animación.
