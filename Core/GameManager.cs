using System.Collections.Generic;
using UnityEngine;
using DuneArena.Buildings;
using DuneArena.Resources;
using DuneArena.State;
using DuneArena.Grid;
using DuneArena.Production;

namespace DuneArena.Core
{
    /// <summary>
    /// Singleton pattern implementation for game management.
    /// Acts as the composition root for dependency injection.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        private const int DefaultGridWidth = 20;
        private const int DefaultGridHeight = 20;
        private const float DefaultCellSize = 2.0f;

        private static GameManager instance;

        [Header("Building Prefabs")]
        [SerializeField] private GameObject spiceHarvesterPrefab;
        [SerializeField] private GameObject windTrapPrefab;
        [SerializeField] private GameObject refineryPrefab;
        [SerializeField] private GameObject barracksPrefab;

        [Header("Grid Settings")]
        [SerializeField] private int gridWidth = DefaultGridWidth;
        [SerializeField] private int gridHeight = DefaultGridHeight;
        [SerializeField] private float cellSize = DefaultCellSize;
        [SerializeField] private Vector3 gridOrigin = Vector3.zero;

        private ResourceManager resourceManager;
        private ProductionManager productionManager;
        private BuildingFactory buildingFactory;
        private GameStateController stateController;
        private GridManager gridManager;
        private List<IBuilding> activeBuildings;

        private PlayModeState playModeState;
        private BuildModeState buildModeState;

        public static GameManager Instance => instance;
        public IResourceManager ResourceManager => resourceManager;
        public IBuildingFactory BuildingFactory => buildingFactory;
        public GameStateController StateController => stateController;
        public GridManager GridManager => gridManager;
        public IReadOnlyList<IBuilding> ActiveBuildings => activeBuildings;

        private void Awake()
        {
            InitializeSingleton();
        }

        private void Start()
        {
            InitializeDependencies();
            InitializeGameStates();
            StartGame();
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;

            productionManager?.Update(deltaTime);
            stateController.HandleInput();
            stateController.UpdateState(deltaTime);
        }

        private void OnDestroy()
        {
            ShutdownDependencies();
        }

        public void EnterBuildMode()
        {
            stateController.ChangeState(buildModeState);
        }

        public void EnterPlayMode()
        {
            stateController.ChangeState(playModeState);
        }

        private void InitializeSingleton()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void InitializeDependencies()
        {
            activeBuildings = new List<IBuilding>();

            resourceManager = new ResourceManager();
            resourceManager.Initialize();

            productionManager = new ProductionManager(resourceManager);
            productionManager.Initialize();

            gridManager = new GridManager(gridWidth, gridHeight, cellSize, gridOrigin);
            gridManager.Initialize();

            Dictionary<BuildingType, GameObject> prefabs = CreatePrefabDictionary();
            buildingFactory = new BuildingFactory(prefabs, resourceManager, productionManager);

            stateController = new GameStateController();
            stateController.Initialize();
        }

        private void InitializeGameStates()
        {
            playModeState = new PlayModeState(activeBuildings, EnterBuildMode);

            buildModeState = new BuildModeState(
                buildingFactory,
                gridManager,
                EnterPlayMode,
                OnBuildingPlaced
            );
        }

        private void StartGame()
        {
            stateController.ChangeState(playModeState);
        }

        private void ShutdownDependencies()
        {
            stateController?.Shutdown();
            productionManager?.Shutdown();
            gridManager?.Shutdown();
            resourceManager?.Shutdown();
        }

        private Dictionary<BuildingType, GameObject> CreatePrefabDictionary()
        {
            return new Dictionary<BuildingType, GameObject>
            {
                { BuildingType.SpiceHarvester, spiceHarvesterPrefab },
                { BuildingType.WindTrap, windTrapPrefab },
                { BuildingType.Refinery, refineryPrefab },
                { BuildingType.Barracks, barracksPrefab }
            };
        }

        private void OnBuildingPlaced(BuildingType type)
        {
            Debug.Log($"Building placed: {type}");
        }

        public void RegisterBuilding(IBuilding building)
        {
            if (building != null && !activeBuildings.Contains(building))
            {
                activeBuildings.Add(building);
            }
        }

        public void UnregisterBuilding(IBuilding building)
        {
            activeBuildings.Remove(building);
        }
    }
}
