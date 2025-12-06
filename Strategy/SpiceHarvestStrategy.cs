using DuneArena.Resources;

namespace DuneArena.Strategy
{
    /// <summary>
    /// Strategy for harvesting spice from the desert.
    /// Used by SpiceHarvester buildings.
    /// </summary>
    public class SpiceHarvestStrategy : IProductionStrategy
    {
        private const int SpicePerCycle = 5;
        private const float HarvestIntervalSeconds = 1.0f;

        public void Produce(IResourceManager resourceManager)
        {
            resourceManager.AddResource(ResourceType.Spice, SpicePerCycle);
        }

        public float GetProductionInterval()
        {
            return HarvestIntervalSeconds;
        }

        public string GetProductionDescription()
        {
            return $"+{SpicePerCycle} Spice every {HarvestIntervalSeconds}s";
        }
    }
}
