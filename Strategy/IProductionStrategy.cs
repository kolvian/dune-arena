using DuneArena.Resources;

namespace DuneArena.Strategy
{
    /// <summary>
    /// Strategy pattern interface for building production behaviors.
    /// Different buildings can use different strategies for resource production.
    /// </summary>
    public interface IProductionStrategy
    {
        void Produce(IResourceManager resourceManager);
        float GetProductionInterval();
        string GetProductionDescription();
    }
}
