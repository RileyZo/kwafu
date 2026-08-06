using Godot;
using SunriseSunset;
using System.Collections.Generic;

namespace SunriseSunset
{
	public partial class Galaxy : Node2D, IServicesContainer
	{
		[Signal] public delegate void TargetStateUpdatedEventHandler(Vector2 position, float rotation);

		[Export] public Godot.Collections.Array<Node> Services { get; set; }
		[Export] public Node2D Star;
		[Export] public Godot.Collections.Array<PlanetOrbit> Orbits;

        public RenderZoomService RenderZoomService;

        private List<Planet> _planets = [];
		private bool _isPositionLocked = false;
		private bool _isRotationLocked = false;

        // 初始化行星实例
        public override void _Ready()
        {
			// 查找服务
			RenderZoomService = ServiceFinder.FindService<RenderZoomService>(this);

			// 订阅和解绑缩放变化信号
			RenderZoomService.ZoomUpdated += QueueRedraw;
			TreeExiting += () => RenderZoomService.ZoomUpdated -= QueueRedraw;

			// 实例化并初始化行星
            foreach (var orbit in Orbits)
			{
				var planet = orbit.PlanetScene.Instantiate<Planet>();
                planet.Orbit = orbit;
                _planets.Add(planet);
				Star.AddChild(planet);
            }
        }

		// 绘制行星轨道
        public override void _Draw()
        {
            foreach (var orbit in Orbits)
			{
				DrawCircle(
					position: Star.Position,
					radius: orbit.Radius,
					filled: false,
					color: orbit.Color,
					width: orbit.Width / RenderZoomService.Zoom,
					antialiased: true
				);
			}
        }

		// 加快模拟速度
		public void IncreaseSimulationSpeed()
        {
			Engine.TimeScale *= 2.0f;
        }

        // 改变锁定状态
		public void TogglePositionLock(bool isLock) => _isPositionLocked = isLock;
		public void ToggleRotationLock(bool isLock) => _isRotationLocked = isLock;

        public override void _Process(double delta)
        {
			if (_isPositionLocked || _isRotationLocked)
			{
				var planet = _planets[0]; // 锁定第一个行星
				EmitSignal(SignalName.TargetStateUpdated, planet.GlobalPosition, planet.GlobalRotation,_isPositionLocked, _isRotationLocked);
            }
        }
    }
}
