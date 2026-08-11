using Godot;
using SunriseSunset;
using System.Collections.Generic;

namespace SunriseSunset
{
	public partial class Galaxy : Node2D
	{
		[Export] public Node2D Star { get; private set; }
		[Export] public Godot.Collections.Array<PackedScene> PlanetScenes { get; private set; }

		public CameraService CameraService;

		private List<Planet> _planets = [];
		private bool _isPositionLocked = false;
		private bool _isRotationLocked = false;

        // 初始化行星实例
        public override void _EnterTree()
        {
			// 查找服务
			CameraService = ServiceFinder.FindService<CameraService>(this);

			// 获取存档数据
			var data = new GalaxyData
			{
				MigratePlanet = new PlanetData
				{
					OrbitPhase = 0,
					Rotation = 0,
				}
			};

			// 订阅和解绑缩放变化信号
			CameraService.ZoomUpdated += QueueRedraw;
			TreeExiting += () => CameraService.ZoomUpdated -= QueueRedraw;

			// 实例化并初始化行星
			foreach (var scene in PlanetScenes)
			{
				var planet = scene.Instantiate<Planet>();
				_planets.Add(planet);
				AddChild(planet);
				planet.ApplySaveData(data.MigratePlanet);
			}

			// 为相机服务提供锁定目标
			CameraService.TargetPositionGetter = () => _planets[0].GlobalPosition;
			CameraService.TargetRotationGetter = () => _planets[0].GlobalRotation;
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
