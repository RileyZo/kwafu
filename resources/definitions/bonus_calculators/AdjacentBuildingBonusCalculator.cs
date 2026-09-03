using Godot;
using Godot.Collections;
using SunriseSunset;
using System.Linq;

namespace SunriseSunset.Definitions
{
    [GlobalClass]
    public partial class AdjacentBuildingBonusCalculator : BonusCalculator
    {
        [Export] public Dictionary<Building, float> TargetBuildings = [];

        public override float CalculateBonus(MigrationRegion region, Building[] adjacentBuildings)
        {
            float result = 0;
            foreach ((Building building, float weight) in TargetBuildings)
            {
                if (adjacentBuildings.Contains(building))
                {
                    result += weight;
                }
            }
            return Mathf.Min(result, 1.0f);
        }
    }
}
