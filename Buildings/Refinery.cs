using DuneArena.Strategy;

namespace DuneArena.Buildings
{
    /// <summary>
    /// Refines raw spice into more valuable resources.
    /// Uses SpiceRefiningStrategy for production (requires power).
    /// </summary>
    public class Refinery : Building
    {
        public override BuildingType Type => BuildingType.Refinery;

        private void Awake()
        {
        }

        public override void Activate()
        {
            var gameManager = Core.GameManager.Instance;
            if (gameManager != null)
            {
                SetProductionStrategy(new SpiceRefiningStrategy(gameManager.ResourceManager));
            }

            base.Activate();
        }
    }
}
