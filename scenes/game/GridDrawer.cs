using Godot;
using System.Collections.Generic;
using SunriseSunset;

namespace SunriseSunset
{
    public partial class GridDrawer : Node2D
    {
        [Export] public float GridWidth = 128.0f;
        [Export] public float LineWidth = 1.5f;
        [Export] public Color LineColor = new Color(0.1608f, 0.1608f, 0.1608f, 1.0f);

        public RenderZoomService RenderZoomService;

        private Vector2 _cameraPosition = new Vector2();
        private Vector2 _cameraOffset = Vector2.Zero;

        public void OnCameraPositionChanged(Vector2 position)
        {
            _cameraPosition = position;
            QueueRedraw();
        }

        public void OnCameraOffsetChanged(Vector2 offset)
        {
            _cameraOffset = offset;
            QueueRedraw();
        }

        public override void _Ready()
        {
            RenderZoomService = ServiceFinder.FindService<RenderZoomService>(this);

            if (RenderZoomService != null)
            {
                RenderZoomService.ZoomUpdated += QueueRedraw;
                TreeExiting += () => RenderZoomService.ZoomUpdated -= QueueRedraw;
            }
        }

        public override void _Draw()
        {
            if (RenderZoomService == null) return;
    
            Vector2 screenSize = GetViewportRect().Size;

            // 若屏幕大小小于单个单元格，则不绘制网格
            if (screenSize / RenderZoomService.Zoom < new Vector2(GridWidth, GridWidth)) return;

            Vector2 center = _cameraPosition + _cameraOffset;
            float zoom = RenderZoomService.Zoom;

            // 计算对角线长度
            float diagLength = Mathf.Sqrt(screenSize.X * screenSize.X + screenSize.Y * screenSize.Y);
            float halfDiag = diagLength / 2 / zoom;
    
            // 使用对角线作为正方形边长，无论怎么旋转都能覆盖
            Vector2 start = center - new Vector2(halfDiag, halfDiag);
            Vector2 end = center + new Vector2(halfDiag, halfDiag);

            List<Vector2> points = new();

            // 绘制垂直线
            float minX = Mathf.Ceil(start.X / GridWidth) * GridWidth;
            for (float x = minX; x <= end.X; x += GridWidth)
            {
                points.Add(new Vector2(x, start.Y));
                points.Add(new Vector2(x, end.Y));
            }

            // 绘制水平线
            float minY = Mathf.Ceil(start.Y / GridWidth) * GridWidth;
            for (float y = minY; y <= end.Y; y += GridWidth)
            {
                points.Add(new Vector2(start.X, y));
                points.Add(new Vector2(end.X, y));
            }

            DrawMultiline(points.ToArray(), LineColor, LineWidth / zoom);
        }
    }
}