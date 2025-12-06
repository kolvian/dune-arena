using DuneArena.Strategy;

namespace DuneArena.Buildings
{
    /// <summary>
    /// Generates power from desert winds.
    /// Uses PowerGenerationStrategy for production.
    /// </summary>
    public class WindTrap : Building
    {
        public override BuildingType Type => BuildingType.WindTrap;

        private void Awake()
        {
            SetProductionStrategy(new PowerGenerationStrategy());
        }
    }
}
