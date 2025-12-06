using DuneArena.Resources;

namespace DuneArena.Strategy
{
    /// <summary>
    /// Strategy for refining raw spice into more valuable resources.
    /// Used by Refinery buildings. Requires power to operate.
    /// </summary>
    public class SpiceRefiningStrategy : IProductionStrategy
    {
        private const int SpicePerCycle = 5;
        private const int PowerRequired = 1;
        private const float RefiningIntervalSeconds = 2.5f;

        private readonly IResourceManager resourceManager;

        public SpiceRefiningStrategy(IResourceManager resourceManager)
        {
            this.resourceManager = resourceManager;
        }

        public void Produce(IResourceManager resourceManager)
        {
            if (resourceManager.HasEnoughResource(ResourceType.Power, PowerRequired))
            {
                resourceManager.SpendResource(ResourceType.Power, PowerRequired);
                resourceManager.AddResource(ResourceType.Spice, SpicePerCycle);
            }
        }

        public float GetProductionInterval()
        {
            return RefiningIntervalSeconds;
        }

        public string GetProductionDescription()
        {
            return $"+{SpicePerCycle} Spice (costs {PowerRequired} Power) every {RefiningIntervalSeconds}s";
        }
    }
}
