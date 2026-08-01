using Godot;
using SunriseSunset;
using System;

namespace SunriseSunset
{
	public partial class MigratePlanet : Planet
	{
		[Export] public MigrateManager MigrateManager;

        // 每物理帧更新树的光照状态
        public override void _PhysicsProcess(double delta)
        {
            UpdateRotationAndPhase(delta);
            MigrateManager.UpdateTreesLightState(-Position, Rotation);
        }
	}
}
