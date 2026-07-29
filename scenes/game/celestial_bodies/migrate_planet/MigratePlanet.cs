using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class MigratePlanet : Planet
	{
		[Export] public MigrateManager MigrateManager;

        public override void _EnterTree()
        {
            base._EnterTree();
            MigrateManager.SurfaceHeight = PlanetDrawer.OutlineRadius;
        }

        public override void _Ready()
        {
            base._Ready();
            MigrateManager.SpawnTree();
        }
	}
}
