using System;
using DuneArena.Core;

namespace DuneArena.State
{
    /// <summary>
    /// State pattern context that manages game state transitions.
    /// Controls switching between different game modes.
    /// </summary>
    public class GameStateController : IGameService
    {
        private IGameState currentState;

        public event Action<IGameState> OnStateChanged;

        public IGameState CurrentState => currentState;

        public void Initialize()
        {
        }

        public void Shutdown()
        {
            currentState?.Exit();
            currentState = null;
        }

        public void ChangeState(IGameState newState)
        {
            if (newState == null)
            {
                return;
            }

            currentState?.Exit();
            currentState = newState;
            currentState.Enter();

            OnStateChanged?.Invoke(currentState);
        }

        public void HandleInput()
        {
            currentState?.HandleInput();
        }

        public void UpdateState(float deltaTime)
        {
            currentState?.UpdateState(deltaTime);
        }

        public bool IsInState<T>() where T : IGameState
        {
            return currentState is T;
        }
    }
}
