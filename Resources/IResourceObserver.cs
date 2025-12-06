namespace DuneArena.Resources
{
    /// <summary>
    /// Observer interface for the Observer pattern.
    /// Implemented by classes that need to react to resource changes.
    /// </summary>
    public interface IResourceObserver
    {
        void OnResourceChanged(ResourceType resourceType, int oldValue, int newValue);
    }
}
