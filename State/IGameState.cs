namespace DuneArena.State
{
    /// <summary>
    /// State pattern interface for game states.
    /// Defines the contract for all game state implementations.
    /// </summary>
    public interface IGameState
    {
        string StateName { get; }

        void Enter();
        void Exit();
        void HandleInput();
        void UpdateState(float deltaTime);
    }
}
