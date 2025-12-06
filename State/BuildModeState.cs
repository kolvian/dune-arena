using System;
using UnityEngine;
using DuneArena.Buildings;
using DuneArena.Grid;

namespace DuneArena.State
{
    /// <summary>
    /// Building placement state where players can place new structures.
    /// Shows grid overlay and handles building placement input.
    /// </summary>
    public class BuildModeState : IGameState
    {
        private const string StateNameValue = "Build Mode";

        private readonly IBuildingFactory buildingFactory;
        private readonly GridManager gridManager;
        private readonly Action onExitBuildMode;
        private readonly Action<BuildingType> onBuildingPlaced;

        private BuildingType selectedBuildingType;
        private bool hasSelection;

        public string StateName => StateNameValue;

        public BuildModeState(
            IBuildingFactory factory,
            GridManager grid,
            Action exitCallback,
            Action<BuildingType> buildingPlacedCallback)
        {
            buildingFactory = factory;
            gridManager = grid;
            onExitBuildMode = exitCallback;
            onBuildingPlaced = buildingPlacedCallback;
            hasSelection = false;
        }

        public void Enter()
        {
            Debug.Log("Entered Build Mode - Press B to exit, 1-4 to select building");
            hasSelection = false;
        }

        public void Exit()
        {
            Debug.Log("Exited Build Mode");
            hasSelection = false;
        }

        public void HandleInput()
        {
            HandleBuildingSelection();
            HandlePlacement();
            HandleExitInput();
        }

        public void UpdateState(float deltaTime)
        {
        }

        public void SelectBuilding(BuildingType type)
        {
            selectedBuildingType = type;
            hasSelection = true;
            Debug.Log($"Selected building: {type}");
        }

        private void HandleBuildingSelection()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                SelectBuilding(BuildingType.SpiceHarvester);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                SelectBuilding(BuildingType.WindTrap);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                SelectBuilding(BuildingType.Refinery);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                SelectBuilding(BuildingType.Barracks);
            }
        }

        private void HandlePlacement()
        {
            if (!hasSelection || !Input.GetMouseButtonDown(0))
            {
                return;
            }

            Vector3 mousePosition = Input.mousePosition;
            Ray ray = UnityEngine.Camera.main.ScreenPointToRay(mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                TryPlaceBuilding(hit.point);
            }
        }

        private void TryPlaceBuilding(Vector3 worldPosition)
        {
            Vector2Int gridPosition = gridManager.WorldToGridPosition(worldPosition);
            Debug.Log($"World: {worldPosition} -> Grid: {gridPosition}, Within Bounds: {gridManager.IsWithinBounds(gridPosition)}, Available: {gridManager.IsCellAvailable(gridPosition)}");

            if (!gridManager.IsCellAvailable(gridPosition))
            {
                Debug.Log("Cell is not available for building");
                return;
            }

            if (!buildingFactory.CanAffordBuilding(selectedBuildingType))
            {
                Debug.Log("Cannot afford this building");
                return;
            }

            Vector3 snappedPosition = gridManager.GridToWorldPosition(gridPosition);
            IBuilding building = buildingFactory.CreateBuilding(selectedBuildingType, snappedPosition, gridPosition);

            if (building != null)
            {
                gridManager.OccupyCell(gridPosition);
                Core.GameManager.Instance?.RegisterBuilding(building);
                onBuildingPlaced?.Invoke(selectedBuildingType);
            }
        }

        private void HandleExitInput()
        {
            if (Input.GetKeyDown(KeyCode.B) || Input.GetKeyDown(KeyCode.Escape))
            {
                onExitBuildMode?.Invoke();
            }
        }
    }
}
