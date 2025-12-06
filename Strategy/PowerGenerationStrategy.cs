using DuneArena.Resources;

namespace DuneArena.Strategy
{
    /// <summary>
    /// Strategy for generating power from wind traps.
    /// Used by WindTrap buildings.
    /// </summary>
    public class PowerGenerationStrategy : IProductionStrategy
    {
        private const int PowerPerCycle = 5;
        private const float GenerationIntervalSeconds = 1.0f;

        public void Produce(IResourceManager resourceManager)
        {
            resourceManager.AddResource(ResourceType.Power, PowerPerCycle);
        }

        public float GetProductionInterval()
        {
            return GenerationIntervalSeconds;
        }

        public string GetProductionDescription()
        {
            return $"+{PowerPerCycle} Power every {GenerationIntervalSeconds}s";
        }
    }
}
