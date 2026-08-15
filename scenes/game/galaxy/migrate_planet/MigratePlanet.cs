using Godot;
using SunriseSunset;
using SunriseSunset.Data;
using System;

namespace SunriseSunset
{
	public partial class MigratePlanet : Planet
	{
		[Export] public MigrateManager MigrateManager;

        public override void _Ready()
        {
            var data = new MigrationPlanet
            {
                OrbitPhase = 0,
                Rotation = 0
            };

            ApplySaveData(data);
        }

        // 每物理帧更新状态
        public override void _PhysicsProcess(double delta)
        {
            UpdateState(delta);
        }
	}
}
