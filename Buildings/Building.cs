using UnityEngine;
using DuneArena.Resources;
using DuneArena.Strategy;
using DuneArena.Production;

namespace DuneArena.Buildings
{
    /// <summary>
    /// Abstract base class for all buildings.
    /// Uses the Strategy pattern for production behavior.
    /// </summary>
    public abstract class Building : MonoBehaviour, IBuilding
    {
        [SerializeField] private string buildingName;
        [SerializeField] private int spiceCost;
        [SerializeField] private int powerCost;

        private Vector2Int gridPosition;
        private bool isActive;
        private IProductionStrategy productionStrategy;
        private ProductionManager productionManager;

        public abstract BuildingType Type { get; }
        public string BuildingName => buildingName;
        public int SpiceCost => spiceCost;
        public int PowerCost => powerCost;
        public bool IsActive => isActive;
        public Vector2Int GridPosition => gridPosition;

        protected IProductionStrategy ProductionStrategy
        {
            get => productionStrategy;
            set => productionStrategy = value;
        }

        public virtual void Initialize(Vector2Int position)
        {
            gridPosition = position;
            isActive = false;
        }

        public void SetProductionManager(ProductionManager manager)
        {
            productionManager = manager;
        }

        public void SetProductionStrategy(IProductionStrategy strategy)
        {
            productionStrategy = strategy;
        }

        public virtual void Activate()
        {
            isActive = true;

            if (productionStrategy != null && productionManager != null)
            {
                productionManager.RegisterProducer(productionStrategy);
            }
        }

        public virtual void Deactivate()
        {
            if (productionStrategy != null && productionManager != null)
            {
                productionManager.UnregisterProducer(productionStrategy);
            }

            isActive = false;
        }

        public virtual void UpdateBuilding(float deltaTime)
        {
        }

        public virtual void Demolish()
        {
            Deactivate();
            Destroy(gameObject);
        }

        protected void SetBuildingName(string name)
        {
            buildingName = name;
        }

        protected void SetSpiceCost(int cost)
        {
            spiceCost = cost;
        }

        protected void SetPowerCost(int cost)
        {
            powerCost = cost;
        }
    }
}
