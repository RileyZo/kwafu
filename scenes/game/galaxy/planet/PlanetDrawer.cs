using Godot;
using SunriseSunset;
using System;
using System.Collections.Generic;

namespace SunriseSunset
{
	[GlobalClass]
	public partial class PlanetDrawer : Node2D
	{
        [Export] public float OutlineRadius;
        [Export] public float OutlineWidth;
        [Export] public Color OutlineColor;
        [Export] public int MeridianCount;
        [Export] public float MeridianWidth;
        [Export] public Color MeridianColor;

        public RenderZoomService RenderZoomService;

        // 经线绘制点位置
        private List<Vector2> _meridianPoints = new();

        // 初始化经线绘制点位置
        public override void _Ready()
        {
            RenderZoomService = ServiceFinder.FindService<RenderZoomService>(this);

            // 连接渲染缩放服务信号
            RenderZoomService.ZoomUpdated += QueueRedraw;

            for (double angle = 0; angle <= 2 * Math.PI; angle += 2 * Math.PI / MeridianCount)
            {
                _meridianPoints.Add(Vector2.Zero);
                _meridianPoints.Add(
                    new Vector2((float)Math.Sin(angle), (float)Math.Cos(angle)) * OutlineRadius
                );
            }
        }

        public override void _Draw()
        {
            // 绘制外轮廓
            DrawCircle(
                position: Vector2.Zero,
                radius: OutlineRadius,
                color: OutlineColor,
                filled: false,
                width: OutlineWidth,
                antialiased: true
            );

            // 绘制经线
            DrawMultiline(
                points: _meridianPoints.ToArray(),
                color: MeridianColor,
                width: MeridianWidth / RenderZoomService.Zoom,
                antialiased: false
            );
        }

        // 销毁时解绑信号
        public override void _ExitTree()
        {
            RenderZoomService.ZoomUpdated -= QueueRedraw;
        }
    }
}
