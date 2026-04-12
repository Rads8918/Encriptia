using System;
using UnityEngine;
using TetrisCoopPuzzle.Effects;

namespace CoopSplitTetris
{
    public enum PlayerIndex { Player1, Player2 }

    /// <summary>Singleton: puntuación cooperativa, niveles, victoria/derrota.</summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] int winTargetScore = 5000;
        [SerializeField] int pointsPerLevel = 500;
        [SerializeField] int maxLevel = 10;
        [SerializeField] float baseStepDelay = 1f;
        [SerializeField] float minStepDelay = 0.12f;
        [SerializeField] float timeLimitSeconds = 0f;
        [SerializeField] MergeScoreEffect mergeScoreEffect;
        [SerializeField] EndScreenManager endScreenManager;
        [SerializeField] LevelUpEffect levelUpEffect;

        int _shared, _p1, _p2, _level = 1;
        int _gravityLevel = 1;
        int _snapSh, _snapP1, _snapP2;
        float _playTime;
        bool _ended;

        public int SharedScore => _shared;
        public int Player1Score => _p1;
        public int Player2Score => _p2;
        public int CurrentLevel => _level;
        public int WinTarget => winTargetScore;
        public bool GameEnded => _ended;

        public event Action<int, int, int> OnScoresChanged;
        public event Action<int> OnLevelChanged;
        public event Action OnWin;
        public event Action OnLose;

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
            if (_playTime >= timeLimitSeconds && _shared < winTargetScore) NotifyTimeOut();
        }

        void OnDestroy() { if (Instance == this) Instance = null; }

        void SnapScores()
        {
            _snapSh = _shared;
            _snapP1 = _p1;
            _snapP2 = _p2;
        }

        void AfterScoreMutation()
        {
            int dSh = _shared - _snapSh;
            int d1 = _p1 - _snapP1;
            int d2 = _p2 - _snapP2;
            SnapScores();
            if (dSh > 0 && mergeScoreEffect != null) mergeScoreEffect.TriggerMerge(d1, d2, dSh);
        }

        /// <summary>Suma puntos al total compartido y al jugador indicado (soft/hard drop, bloqueo sin líneas).</summary>
        public void AddPieceScore(int pts, PlayerIndex player)
        {
            if (_ended || pts <= 0) return;
            _shared += pts;
            if (player == PlayerIndex.Player1) _p1 += pts; else _p2 += pts;
            OnScoresChanged?.Invoke(_shared, _p1, _p2);
            SyncLevelFromShared();
            TryWin();
            AfterScoreMutation();
        }

        /// <summary>Suma puntos por limpieza de líneas según 1–4 líneas.</summary>
        public void AddLineClearScore(int lines, PlayerIndex player)
        {
            if (_ended || lines <= 0) return;
            int pts = lines switch { 1 => 100, 2 => 300, 3 => 500, _ => 800 };
            _shared += pts;
            if (player == PlayerIndex.Player1) _p1 += pts; else _p2 += pts;
            OnScoresChanged?.Invoke(_shared, _p1, _p2);
            SyncLevelFromShared();
            TryWin();
            AfterScoreMutation();
        }

        /// <summary>Bonificación de combo: suma a compartido y a ambos jugadores.</summary>
        public void AddComboBonus(int bonus, PlayerIndex player)
        {
            if (_ended || bonus <= 0) return;
            _shared += bonus;
            _p1 += bonus;
            _p2 += bonus;
            OnScoresChanged?.Invoke(_shared, _p1, _p2);
            SyncLevelFromShared();
            TryWin();
            AfterScoreMutation();
            Debug.Log("Bonus combo aplicado: +" + bonus + " (jugador " + player + ").");
        }

        /// <summary>Retardo de gravedad según nivel de gravedad aplicado (puede retrasarse vs. nivel lógico).</summary>
        public float GetGravityStepDelay()
        {
            float t = Mathf.Max(0f, _gravityLevel - 1) * 0.09f;
            return Mathf.Max(minStepDelay, baseStepDelay - t);
        }

        /// <summary>Confirma el nivel de gravedad tras animación de subida de nivel.</summary>
        public void CommitGravityLevel(int level)
        {
            _gravityLevel = Mathf.Clamp(level, 1, maxLevel);
            Debug.Log("Gravedad actualizada a nivel " + _gravityLevel + ".");
        }

        /// <summary>Sube nivel lógico (la gravedad sigue en CommitGravityLevel).</summary>
        public void LevelUp()
        {
            if (_level >= maxLevel) return;
            _level++;
            OnLevelChanged?.Invoke(_level);
            if (levelUpEffect == null) CommitGravityLevel(_level);
        }

        /// <summary>Notifica game over en el tablero del jugador (derrota global).</summary>
        public void NotifyGameOver(PlayerIndex _)
        {
            if (_ended) return;
            _ended = true;
            if (endScreenManager != null) endScreenManager.TriggerLose(_shared);
            OnLose?.Invoke();
        }

        void NotifyTimeOut()
        {
            if (_ended) return;
            _ended = true;
            Debug.Log("Tiempo agotado sin alcanzar el objetivo.");
            if (endScreenManager != null) endScreenManager.TriggerLose(_shared);
            OnLose?.Invoke();
        }

        void SyncLevelFromShared()
        {
            int want = Mathf.Min(maxLevel, 1 + _shared / pointsPerLevel);
            while (_level < want) LevelUp();
        }

        void TryWin()
        {
            if (_ended || _shared < winTargetScore) return;
            _ended = true;
            if (endScreenManager != null) endScreenManager.TriggerWin();
            else OnWin?.Invoke();
            Debug.Log("Objetivo de " + winTargetScore + " puntos alcanzado.");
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
