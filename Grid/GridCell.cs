using UnityEngine;

namespace DuneArena.Grid
{
    /// <summary>
    /// Represents a single cell in the building grid.
    /// Tracks occupancy and position information.
    /// </summary>
    public class GridCell
    {
        private readonly Vector2Int gridPosition;
        private bool isOccupied;

        public Vector2Int GridPosition => gridPosition;
        public bool IsOccupied => isOccupied;

        public GridCell(Vector2Int position)
        {
            gridPosition = position;
            isOccupied = false;
        }

        public void Occupy()
        {
            isOccupied = true;
        }

        public void Clear()
        {
            isOccupied = false;
        }
    }
}
