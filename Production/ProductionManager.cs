using System.Collections.Generic;
using UnityEngine;
using DuneArena.Core;
using DuneArena.Resources;
using DuneArena.Strategy;

namespace DuneArena.Production
{
    /// <summary>
    /// Centralized production manager that handles all resource generation.
    /// Buildings register their production strategies here.
    /// Refineries provide multiplicative bonuses to spice production.
    /// </summary>
    public class ProductionManager : IGameService
    {
        private readonly IResourceManager resourceManager;
        private readonly Dictionary<IProductionStrategy, int> productionStrategies;
        private float productionTimer;
        private int refinerCount;

        private const float ProductionIntervalSeconds = 1.0f;

        public ProductionManager(IResourceManager resourceManager)
        {
            this.resourceManager = resourceManager;
            productionStrategies = new Dictionary<IProductionStrategy, int>();
            productionTimer = 0f;
        }

        public void Initialize()
        {
            productionTimer = 0f;
        }

        public void Shutdown()
        {
            productionStrategies.Clear();
        }

        public void Update(float deltaTime)
        {
            productionTimer += deltaTime;

            if (productionTimer >= ProductionIntervalSeconds)
            {
                ProduceAllResources();
                productionTimer -= ProductionIntervalSeconds;
            }
        }

        public void RegisterProducer(IProductionStrategy strategy)
        {
            if (strategy == null)
            {
                return;
            }

            if (strategy is SpiceRefiningStrategy)
            {
                refinerCount++;
                Debug.Log($"Registered Refinery. Total refineries: {refinerCount}, Multiplier: {GetSpiceMultiplier()}x");
            }
            else
            {
                if (productionStrategies.ContainsKey(strategy))
                {
                    productionStrategies[strategy]++;
                }
                else
                {
                    productionStrategies[strategy] = 1;
                }

                Debug.Log($"Registered producer: {strategy.GetProductionDescription()}, Total count: {productionStrategies[strategy]}");
            }
        }

        public void UnregisterProducer(IProductionStrategy strategy)
        {
            if (strategy == null)
            {
                return;
            }

            if (strategy is SpiceRefiningStrategy)
            {
                refinerCount--;
            }
            else if (productionStrategies.ContainsKey(strategy))
            {
                productionStrategies[strategy]--;

                if (productionStrategies[strategy] <= 0)
                {
                    productionStrategies.Remove(strategy);
                }
            }
        }

        private void ProduceAllResources()
        {
            int spiceMultiplier = GetSpiceMultiplier();

            foreach (var kvp in productionStrategies)
            {
                IProductionStrategy strategy = kvp.Key;
                int count = kvp.Value;

                if (strategy is SpiceHarvestStrategy)
                {
                    int totalSpice = 5 * count * spiceMultiplier;
                    resourceManager.AddResource(ResourceType.Spice, totalSpice);
                }
                else
                {
                    for (int i = 0; i < count; i++)
                    {
                        strategy.Produce(resourceManager);
                    }
                }
            }
        }

        private int GetSpiceMultiplier()
        {
            if (refinerCount <= 0)
            {
                return 1;
            }

            int multiplier = 1;
            for (int i = 0; i < refinerCount; i++)
            {
                multiplier *= 2;
            }
            return multiplier;
        }

        public int GetSpicePerSecond()
        {
            int baseSpice = 0;

            foreach (var kvp in productionStrategies)
            {
                if (kvp.Key is SpiceHarvestStrategy)
                {
                    baseSpice += 5 * kvp.Value;
                }
            }

            return baseSpice * GetSpiceMultiplier();
        }

        public int GetPowerPerSecond()
        {
            int total = 0;

            foreach (var kvp in productionStrategies)
            {
                if (kvp.Key is PowerGenerationStrategy)
                {
                    total += 5 * kvp.Value;
                }
            }

            return total;
        }
    }
}
