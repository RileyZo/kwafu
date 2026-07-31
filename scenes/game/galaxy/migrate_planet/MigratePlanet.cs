using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class MigratePlanet : Planet
	{
		[Export] public MigrateManager MigrateManager;

        public override void _PhysicsProcess(double delta)
        {
            MigrateManager.SunriseLineAngle = (float)PhaseAngle + Mathf.Pi / 2 - Rotation;
            MigrateManager.QueueRedraw();
        }
	}
}
