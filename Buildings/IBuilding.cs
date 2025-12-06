using UnityEngine;

namespace DuneArena.Buildings
{
    /// <summary>
    /// Interface for all buildings in the game.
    /// Defines the contract that all building types must follow.
    /// </summary>
    public interface IBuilding
    {
        BuildingType Type { get; }
        string BuildingName { get; }
        int SpiceCost { get; }
        int PowerCost { get; }
        bool IsActive { get; }
        Vector2Int GridPosition { get; }

        void Initialize(Vector2Int gridPosition);
        void Activate();
        void Deactivate();
        void UpdateBuilding(float deltaTime);
        void Demolish();
    }
}
