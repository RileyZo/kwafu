using Godot;
using SunriseSunset;
using System;

namespace SunriseSunset
{
	public partial class MigratePlanet : Planet
	{
		[Export] public MigrateManager MigrateManager;

        public override void _Ready()
        {
            MigrateManager.SpawnMigrateTree();
        }

        // 每物理帧更新自己和树的光照状态
        public override void _PhysicsProcess(double delta)
        {
            UpdateState(delta);
            MigrateManager.TriggerUpdate(delta, LightDirection);
        }
	}
}
