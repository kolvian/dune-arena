using UnityEngine;
using DuneArena.Core;

namespace DuneArena.Grid
{
    /// <summary>
    /// Visualizes the building grid using Gizmos and procedural lines.
    /// Automatically shows/hides based on game state.
    /// </summary>
    public class GridVisualizer : MonoBehaviour
    {
        [Header("Visual Settings")]
        [SerializeField] private Color gridColor = new Color(0.2f, 0.5f, 1f, 0.3f);
        [SerializeField] private float lineWidth = 0.05f;
        [SerializeField] private float gridHeight = 0.1f;

        private GridManager gridManager;
        private Material lineMaterial;
        private bool shouldShow;

        private void Start()
        {
            CreateLineMaterial();
        }

        private void Update()
        {
            UpdateVisibility();
        }

        private void OnRenderObject()
        {
            if (!shouldShow || gridManager == null)
            {
                return;
            }

            DrawGrid();
        }

        private void UpdateVisibility()
        {
            var gameManager = GameManager.Instance;
            if (gameManager == null)
            {
                shouldShow = false;
                return;
            }

            if (gridManager == null)
            {
                gridManager = gameManager.GridManager;
            }

            shouldShow = gameManager.StateController != null &&
                         gameManager.StateController.IsInState<State.BuildModeState>();
        }

        private void DrawGrid()
        {
            lineMaterial.SetPass(0);

            GL.PushMatrix();
            GL.MultMatrix(Matrix4x4.identity);
            GL.Begin(GL.LINES);
            GL.Color(gridColor);

            int width = gridManager.Width;
            int height = gridManager.Height;
            float cellSize = gridManager.CellSize;

            for (int x = 0; x <= width; x++)
            {
                Vector3 start = gridManager.GridToWorldPosition(new Vector2Int(x, 0));
                Vector3 end = gridManager.GridToWorldPosition(new Vector2Int(x, height));

                start.y = gridHeight;
                end.y = gridHeight;

                GL.Vertex3(start.x, start.y, start.z);
                GL.Vertex3(end.x, end.y, end.z);
            }

            for (int z = 0; z <= height; z++)
            {
                Vector3 start = gridManager.GridToWorldPosition(new Vector2Int(0, z));
                Vector3 end = gridManager.GridToWorldPosition(new Vector2Int(width, z));

                start.y = gridHeight;
                end.y = gridHeight;

                GL.Vertex3(start.x, start.y, start.z);
                GL.Vertex3(end.x, end.y, end.z);
            }

            GL.End();
            GL.PopMatrix();
        }

        private void CreateLineMaterial()
        {
            Shader shader = Shader.Find("Hidden/Internal-Colored");
            lineMaterial = new Material(shader);
            lineMaterial.hideFlags = HideFlags.HideAndDontSave;
            lineMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            lineMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            lineMaterial.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);
            lineMaterial.SetInt("_ZWrite", 0);
        }
    }
}
