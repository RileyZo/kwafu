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
            // 在存档系统注册保存回调
            SaveService.GetMigraionPlanet = () =>
            {
                return new MigrationPlanet
                {
                    OrbitPhase = PhaseAngle,
                    Rotation = Rotation
                };
            };

            // 从存档系统读取值并应用，若为空就生成默认值
            var data = SaveService.CurrentSave?.MigrationPlanet ?? new MigrationPlanet
            {
                OrbitPhase = 0,
                Rotation = 0
            };

            ApplySaveData(data);
        }

        // 每物理帧更新状态
        public override void _PhysicsProcess(double delta)
        {
            base.UpdateState(delta);
            // 更新树的光照状态
            MigrateManager?.UpdateTreesLightState(LightDirection, Rotation);
        }
    }
}