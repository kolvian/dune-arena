using UnityEngine;

namespace DuneArena.Buildings
{
    /// <summary>
    /// Factory pattern interface for creating buildings.
    /// Enables dependency injection of the building creation system.
    /// </summary>
    public interface IBuildingFactory
    {
        IBuilding CreateBuilding(BuildingType type, Vector3 worldPosition, Vector2Int gridPosition);
        int GetBuildingSpiceCost(BuildingType type);
        int GetBuildingPowerCost(BuildingType type);
        bool CanAffordBuilding(BuildingType type);
    }
}
