using System.Collections.Generic;
using UnityEngine;
using DuneArena.Core;

namespace DuneArena.Grid
{
    /// <summary>
    /// Manages the building placement grid.
    /// Handles position conversion and cell availability.
    /// </summary>
    public class GridManager : IGameService
    {
        private readonly int gridWidth;
        private readonly int gridHeight;
        private readonly float cellSize;
        private readonly Vector3 gridOrigin;
        private readonly Dictionary<Vector2Int, GridCell> cells;

        public int Width => gridWidth;
        public int Height => gridHeight;
        public float CellSize => cellSize;

        public GridManager(int width, int height, float size, Vector3 origin)
        {
            gridWidth = width;
            gridHeight = height;
            cellSize = size;
            gridOrigin = origin;
            cells = new Dictionary<Vector2Int, GridCell>();

            InitializeCells();
        }

        public void Initialize()
        {
        }

        public void Shutdown()
        {
            cells.Clear();
        }

        public Vector2Int WorldToGridPosition(Vector3 worldPosition)
        {
            Vector3 localPosition = worldPosition - gridOrigin;
            int x = Mathf.FloorToInt(localPosition.x / cellSize);
            int z = Mathf.FloorToInt(localPosition.z / cellSize);

            return new Vector2Int(x, z);
        }

        public Vector3 GridToWorldPosition(Vector2Int gridPosition)
        {
            float x = gridPosition.x * cellSize + cellSize / 2f + gridOrigin.x;
            float z = gridPosition.y * cellSize + cellSize / 2f + gridOrigin.z;

            return new Vector3(x, gridOrigin.y, z);
        }

        public bool IsCellAvailable(Vector2Int position)
        {
            if (!IsWithinBounds(position))
            {
                return false;
            }

            if (cells.TryGetValue(position, out GridCell cell))
            {
                return !cell.IsOccupied;
            }

            return true;
        }

        public void OccupyCell(Vector2Int position)
        {
            if (!IsWithinBounds(position))
            {
                return;
            }

            EnsureCellExists(position);
            cells[position].Occupy();
        }

        public void ClearCell(Vector2Int position)
        {
            if (cells.TryGetValue(position, out GridCell cell))
            {
                cell.Clear();
            }
        }

        public bool IsWithinBounds(Vector2Int position)
        {
            return position.x >= 0 &&
                   position.x < gridWidth &&
                   position.y >= 0 &&
                   position.y < gridHeight;
        }

        private void InitializeCells()
        {
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    Vector2Int position = new Vector2Int(x, y);
                    cells[position] = new GridCell(position);
                }
            }
        }

        private void EnsureCellExists(Vector2Int position)
        {
            if (!cells.ContainsKey(position))
            {
                cells[position] = new GridCell(position);
            }
        }
    }
}
