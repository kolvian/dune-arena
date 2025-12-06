namespace DuneArena.Resources
{
    /// <summary>
    /// Interface for the resource management system.
    /// Enables dependency injection of the ResourceManager.
    /// </summary>
    public interface IResourceManager
    {
        int GetResource(ResourceType resourceType);
        void AddResource(ResourceType resourceType, int amount);
        bool SpendResource(ResourceType resourceType, int amount);
        bool HasEnoughResource(ResourceType resourceType, int amount);
        void Subscribe(IResourceObserver observer);
        void Unsubscribe(IResourceObserver observer);
    }
}
