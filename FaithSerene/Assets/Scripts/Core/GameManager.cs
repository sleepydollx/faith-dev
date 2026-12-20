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

    public class GameManager : Monobehaviour
    {
        [Header("References")]
        [SerializeField] private SerenityController serenityController;

        [Header("Settings")]
        [SerializeField] private GameState initialState = GameState.Playing;
        [SerializeField] private KeyCode pauseKey = KeyCode.Escape;
        [SerializeField] private bool endOnSerenityDepleted = true;
        [SerializeField] private bool managerCursorVisible = true;
    }
}