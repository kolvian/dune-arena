using DuneArena.Strategy;

namespace DuneArena.Buildings
{
    /// <summary>
    /// Harvests spice from the desert.
    /// Uses SpiceHarvestStrategy for production.
    /// </summary>
    public class SpiceHarvester : Building
    {
        public override BuildingType Type => BuildingType.SpiceHarvester;

        private void Awake()
        {
            SetProductionStrategy(new SpiceHarvestStrategy());
        }
    }
}
