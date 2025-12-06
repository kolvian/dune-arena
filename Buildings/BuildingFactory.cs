using System;
using System.Collections.Generic;
using UnityEngine;
using DuneArena.Resources;
using DuneArena.Production;

namespace DuneArena.Buildings
{
    /// <summary>
    /// Factory pattern implementation for creating building instances.
    /// Centralizes building creation and cost management.
    /// </summary>
    public class BuildingFactory : IBuildingFactory
    {
        private readonly Dictionary<BuildingType, GameObject> buildingPrefabs;
        private readonly Dictionary<BuildingType, BuildingCost> buildingCosts;
        private readonly IResourceManager resourceManager;
        private readonly ProductionManager productionManager;

        public BuildingFactory(Dictionary<BuildingType, GameObject> prefabs, IResourceManager resourceManager, ProductionManager productionManager)
        {
            buildingPrefabs = prefabs ?? new Dictionary<BuildingType, GameObject>();
            this.resourceManager = resourceManager;
            this.productionManager = productionManager;
            buildingCosts = InitializeBuildingCosts();
        }

        public IBuilding CreateBuilding(BuildingType type, Vector3 worldPosition, Vector2Int gridPosition)
        {
            if (!buildingPrefabs.TryGetValue(type, out GameObject prefab))
            {
                Debug.LogWarning($"No prefab found for building type: {type}");
                return null;
            }

            if (!CanAffordBuilding(type))
            {
                Debug.LogWarning($"Cannot afford building: {type}");
                return null;
            }

            SpendResourcesForBuilding(type);

            GameObject buildingObject = UnityEngine.Object.Instantiate(prefab, worldPosition, Quaternion.identity);
            Building building = buildingObject.GetComponent<Building>();

            if (building == null)
            {
                Debug.LogError($"Prefab for {type} does not have a Building component");
                UnityEngine.Object.Destroy(buildingObject);
                return null;
            }

            building.SetProductionManager(productionManager);
            building.Initialize(gridPosition);
            building.Activate();

            return building;
        }

        public int GetBuildingSpiceCost(BuildingType type)
        {
            if (buildingPrefabs.TryGetValue(type, out GameObject prefab))
            {
                Building building = prefab.GetComponent<Building>();
                if (building != null)
                {
                    return building.SpiceCost;
                }
            }
            return buildingCosts.TryGetValue(type, out BuildingCost cost) ? cost.SpiceCost : 0;
        }

        public int GetBuildingPowerCost(BuildingType type)
        {
            if (buildingPrefabs.TryGetValue(type, out GameObject prefab))
            {
                Building building = prefab.GetComponent<Building>();
                if (building != null)
                {
                    return building.PowerCost;
                }
            }
            return buildingCosts.TryGetValue(type, out BuildingCost cost) ? cost.PowerCost : 0;
        }

        public bool CanAffordBuilding(BuildingType type)
        {
            int spiceCost = GetBuildingSpiceCost(type);
            int powerCost = GetBuildingPowerCost(type);

            bool hasSpice = resourceManager.HasEnoughResource(ResourceType.Spice, spiceCost);
            bool hasPower = resourceManager.HasEnoughResource(ResourceType.Power, powerCost);

            return hasSpice && hasPower;
        }

        private void SpendResourcesForBuilding(BuildingType type)
        {
            int spiceCost = GetBuildingSpiceCost(type);
            int powerCost = GetBuildingPowerCost(type);

            Debug.Log($"Spending resources for {type}: Spice={spiceCost}, Power={powerCost}");

            if (spiceCost > 0)
            {
                bool spent = resourceManager.SpendResource(ResourceType.Spice, spiceCost);
                Debug.Log($"Spent {spiceCost} spice: {spent}");
            }

            if (powerCost > 0)
            {
                bool spent = resourceManager.SpendResource(ResourceType.Power, powerCost);
                Debug.Log($"Spent {powerCost} power: {spent}");
            }
        }

        private Dictionary<BuildingType, BuildingCost> InitializeBuildingCosts()
        {
            return new Dictionary<BuildingType, BuildingCost>
            {
                { BuildingType.SpiceHarvester, new BuildingCost(0, 0) },
                { BuildingType.WindTrap, new BuildingCost(50, 0) },
                { BuildingType.Refinery, new BuildingCost(100, 5) },
                { BuildingType.Barracks, new BuildingCost(150, 10) }
            };
        }

        private struct BuildingCost
        {
            public int SpiceCost { get; }
            public int PowerCost { get; }

            public BuildingCost(int spiceCost, int powerCost)
            {
                SpiceCost = spiceCost;
                PowerCost = powerCost;
            }
        }
    }
}
