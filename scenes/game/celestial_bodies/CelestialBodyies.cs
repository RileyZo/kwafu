using Godot;
using SunriseSunset;
using System.Collections.Generic;

namespace SunriseSunset
{
	public partial class CelestialBodyies : Node2D
	{
		[Export] public RenderZoomService RenderZoomService;
		[Export] public Godot.Collections.Array<PlanetOrbit> Orbits;

		private List<Planet> _planets = new();

		/// <summary>
		/// 初始化行星实例。
		/// </summary>
        public override void _Ready()
        {
			// 订阅缩放变化信号
			RenderZoomService.ZoomUpdated += QueueRedraw;

            foreach (var orbit in Orbits)
			{
				var planet = orbit.PlanetScene.Instantiate<Planet>();
                planet.RenderZoomService = RenderZoomService;
                planet.Orbit = orbit;
				planet.Star = this;
                _planets.Add(planet);
				AddChild(planet);
			}
        }

		/// <summary>
		/// 绘制行星轨道。
		/// </summary>
        public override void _Draw()
        {
            foreach (var orbit in Orbits)
			{
				DrawCircle(
					position: Vector2.Zero,
					radius: orbit.Radius,
					filled: false,
					color: orbit.Color,
					width: orbit.Width / RenderZoomService.Zoom,
					antialiased: true
				);
			}
        }

		/// <summary>
		/// 每帧更新行星位置。
		/// </summary>
		/// <param name="delta"></param>
		public override void _Process(double delta)
		{
			foreach (var planet in _planets)
				planet.UpdatePosition(delta);
        }

        // 释放时解绑信号
        public override void _ExitTree()
        {
			RenderZoomService.ZoomUpdated -= QueueRedraw;
        }
	}
}
