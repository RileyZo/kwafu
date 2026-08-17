using Godot;
using SunriseSunset;
using System.Collections.Generic;

namespace SunriseSunset
{
	public partial class Galaxy : Node2D
	{
		[Export] private Node2D Star;
		[Export] private Godot.Collections.Array<PackedScene> PlanetScenes;

		public CameraService CameraService;

		private List<Planet> _planets = [];
		private bool _isPositionLocked = false;
		private bool _isRotationLocked = false;
		private bool _isShadowLocked = false;

        // 初始化行星实例
        public override void _EnterTree()
        {
			// 查找服务
			CameraService = ServiceFinder.FindService<CameraService>(this);

			// 订阅和解绑缩放变化信号
			CameraService.ZoomUpdated += QueueRedraw;
			TreeExiting += () => CameraService.ZoomUpdated -= QueueRedraw;

			// 实例化并初始化行星
			foreach (var scene in PlanetScenes)
			{
				var planet = scene.Instantiate<Planet>();
				_planets.Add(planet);
				AddChild(planet);
			}

			// 为相机服务提供锁定目标
			CameraService.TargetPositionGetter = () => _planets[0].GlobalPosition;
			CameraService.TargetRotationGetter = () => _planets[0].GlobalRotation;
			CameraService.TargetShadowRotationGetter = GetShadowAngle;
        }
		/// <summary>
		/// 获取背阳面角度（阴影锁定目标角度）
		/// </summary>
		private float GetShadowAngle()
		{
			var planet = _planets[0];

			Vector2 shadowDir = (planet.GlobalPosition - Star.GlobalPosition).Normalized();
			float angle = Mathf.Atan2(shadowDir.Y, shadowDir.X);

			// 让背阳面朝上
			return angle + Mathf.Pi / 2f;
		}
		// 绘制行星轨道
        public override void _Draw()
        {
            foreach (var planet in _planets)
			{
				DrawCircle(
					position: Star.Position,
					radius: planet.Orbit.Radius,
					filled: false,
					color: planet.Orbit.Color,
					width: planet.Orbit.Width / CameraService.GetCameraZoom().X,
					antialiased: true
				);
			}
        }
    }
}
