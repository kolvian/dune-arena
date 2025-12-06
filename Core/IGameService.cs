namespace DuneArena.Core
{
    /// <summary>
    /// Base interface for all game services, enabling dependency injection.
    /// </summary>
    public interface IGameService
    {
        void Initialize();
        void Shutdown();
    }
}
