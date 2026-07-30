using Godot;
using SunriseSunset;
using System;

namespace SunriseSunset
{
	public partial class Planet : Node2D
	{
        [Export] public float Radius;
		[Export] public float RotateSpeed;
		[Export] public PlanetDrawer PlanetDrawer;
		[Export] public PlanetTexture PlanetTexture;

        public PlanetOrbit Orbit;

		/// <summary>
		/// 当前公转角度。该值会同步更新行星在轨道上的位置。
		/// </summary>
		public double CurrentAngle
		{
			get => _currentAngle;
			private set
			{
				_currentAngle = value;
				Position = new Vector2(
					(float)Math.Cos(value) * Orbit.Radius,
                    (float)Math.Sin(value) * Orbit.Radius);
			}
		}
		private double _currentAngle;

        // 安装渲染变化服务
        public void SetupRenderZoomService(RenderZoomService service) => PlanetDrawer.RenderZoomService = service;

        public override void _Process(double delta)
        {
			// 更新自转
			Rotation += RotateSpeed * (float)delta;

			// 更新公转角度
            CurrentAngle += Orbit.Speed * delta;

			// 更新光影效果
			PlanetTexture.UpdateLigting(Position, Rotation);
        }
    }
}
