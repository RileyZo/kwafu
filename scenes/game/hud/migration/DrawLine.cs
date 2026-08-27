using Godot;

namespace SunriseSunset
{
    public partial class DrawLine : Control
    {
        private Vector2 startPoint = new Vector2(-30, 100);
        private Vector2 endPoint = new Vector2(1757, 100);
        private Color lineColor = Colors.White;
        private float lineWidth = 2.0f;

        public override void _Ready()
        {
            QueueRedraw();
        }

        public override void _Draw()
        {
            DrawLine(startPoint, endPoint, lineColor, lineWidth);
        }

        public void UpdateLine(Vector2 start, Vector2 end)
        {
            startPoint = start;
            endPoint = end;
            QueueRedraw();
        }
    }
}