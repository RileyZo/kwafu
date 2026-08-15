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

        // 初始化行星实例
        public override void _EnterTree()
        {
			// 查找服务
			CameraService = ServiceFinder.FindService<CameraService>(this);

			// 获取存档数据
			var saveData = new GalaxyData
			{
				PlanetDatas = [
					new PlanetData
					{
						OrbitPhase = 0,
						Rotation = 0,
					}
				]
			};

			// 订阅和解绑缩放变化信号
			CameraService.ZoomUpdated += QueueRedraw;
			TreeExiting += () => CameraService.ZoomUpdated -= QueueRedraw;

			// 实例化并初始化行星
			for (int i = 0; i < PlanetScenes.Count; i++)
			{
				var scene = PlanetScenes[i];
				var data = saveData.PlanetDatas[i];
				var planet = scene.Instantiate<Planet>();
				_planets.Add(planet);
				AddChild(planet);
				planet.ApplySaveData(data);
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
