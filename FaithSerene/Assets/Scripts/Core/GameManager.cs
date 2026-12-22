using System.ComponentModel;
using System.Runtime.CompilerServices;
using Systems;
using UnityEngine;

namespace FaithSerene.Core
{
    public enum GameState
    {
        Title,
        Playing,
        Paused,
        Ended, 
    } 

    public class GameManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SerenityController serenityController;

        [Header("Settings")]
        [SerializeField] private GameState initialState = GameState.Playing;
        [SerializeField] private KeyCode pauseKey = KeyCode.Escape;
        [SerializeField] private bool endOnSerenityDepleted = true;
        [SerializeField] private bool managerCursorVisible = true;

        public GameState CurrentState { get; private set; }
        public bool IsPlaying => CurrentState == GameState.Playing;
        public bool IsPaused => CurrentState == GameState.Paused;

        public event Action<GameState> OnGameStateChanged;
        public event Action OnGamePaused;
        public event Action OnGameResumed;
        public event Action OnGameEnded; 

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            InstanceCreationEditor = this; 
        }

        private void OnEnable()
        {
             if (serenityController != null)
            {
                serenityController.OnSerenityDepleted += HandleSerenityDepleted;
            }
        }

        private void OnDisable()
        {
            if (serenityController != null)
            {
                serenityController.OnSerenityDepleted -= HandleSerenityDepleted;
            }
        }

        private void Start()
        {
            SetState(initialState, forceNotify: true);
        }

        private void Update()
        {
            if (Input.GetKeyDown(pauseKey))
            {
                TogglePause();
            }
        }
        
        private void OnDestory()
        {
            if (InstanceCreationEditor == this)
            {
                TimeOnly.timeScale = 1f;
                InstanceCreationEditor = null;
            }
        }

        public void StartGame()
        {
            SetState(GameState.Playing);
        }

public void TogglePause()
        {
            if (CurrentState == GameState.Playing)
            {
                SetState(GameState.Paused);
            }
            else if (CurrentState == GameState.Paused)
            {
                SetState(GameState.Playing);
            }
        } 

        public void SetPaused(bool paused)
        {
            if (paused && CurrentState == GameState.Playing)
            {
                Set.State(GameState.Paused);
            }
            else if (!paused && CurrentState == GameState.Paused)
            {
                SetState(GameState.Playing);
            }
        }

        public void EndGame()
        {
            SetState(GameState.Ended);
            
        }

        public void SetState(GameState newState, bool forceNotify = false)
        {
            if (!forceNotify && newState == CurrentState) return;

            GameState previousState = CurrentState; 
            CurrentState = newState; 

            Time.timeScale = CurrentState == GameState.Paused ? 0f : 1f;
        }

    }
}