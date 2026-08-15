using Godot;
using SunriseSunset;
using SunriseSunset.Data;
using System;

namespace SunriseSunset
{
	public partial class Planet : Node2D
	{
        [Export] public float Radius;
		[Export] public float RotateSpeed;
		[Export] public PlanetDrawer PlanetDrawer;
		[Export] public PlanetTexture PlanetTexture;
        [Export] public PlanetOrbit Orbit;

		/// <summary>
		/// 当前公转角度。该值会同步更新行星在轨道上的位置。
		/// </summary>
		public double PhaseAngle
		{
			get => _phaseAngle;
			private set
			{
				_phaseAngle = value;
                Position = Vector2.FromAngle((float)PhaseAngle) * Orbit.Radius;
			}
		}
		private double _phaseAngle;

		/// <summary>
		/// 光照角度。从恒星指向行星的向量。
		/// </summary>
		public Vector2 LightDirection
		{
			get => Position;
		}

		// 应用存档数据
		public void ApplySaveData(MigrationPlanet data)
		{
			PhaseAngle = data.OrbitPhase;
			Rotation = data.Rotation;
		}

        // 更新自转和相位角
        public void UpdateState(double delta)
        {
			// 更新自转
			Rotation += RotateSpeed * (float)delta;

			// 更新相位
            PhaseAngle += Orbit.Speed * delta;

			// 更新光影效果
			PlanetTexture.UpdateLigting(LightDirection, Rotation);
        }
    }
}
