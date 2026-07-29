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

		// 渲染缩放服务
		public RenderZoomService RenderZoomService;

		// 轨道数据
        public PlanetOrbit Orbit;

		// 恒星
		public Node2D Star;

		// 当前运行角度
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

		// 初始化
        public override void _EnterTree()
        {
            PlanetDrawer.RenderZoomService = RenderZoomService;
        }

		// 根据轨道数据更新自身位置
		public void UpdatePosition(double delta)
		{
			CurrentAngle += Orbit.Speed * delta;
		}

        public override void _Process(double delta)
        {
			Rotation += RotateSpeed * (float)delta;
			UpdatePosition(delta);
			PlanetTexture.UpdateShaderAndLight(Star.Position, Position, Rotation);
        }
    }
}
