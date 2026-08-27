using Godot;
using SunriseSunset;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
	public partial class TechnologyNode : Control
	{
        [Export] public Button Button;
        [Export] private TextureRect Icon;
        [Export] private float Radius;
		[Export] private Color Color;
		[Export] private float Width;

		private Vector2 _predecessorNodePosition;

		private Technology _resource;

        public override void _Draw()
        {
			DrawCircle(
				position: Position + Icon.Texture.GetSize() / 2,
				radius: Radius,
				color: Color,
				filled: false,
				width: Width,
				antialiased: false
			);

			DrawLine(
				from: Position.MoveToward(Position, Radius),
				to: _predecessorNodePosition.MoveToward(_predecessorNodePosition, Radius),
				color: Color,
				width: Width,
				antialiased: false
			);
        }

		public void UpdateLine(Vector2 predecessorNodePosition)
		{
			_predecessorNodePosition = predecessorNodePosition;
			QueueRedraw();
		}

		public void ApplyTechnologyRescource(Technology rescource)
		{
			Icon.Texture = rescource.Icon;
		}
	}
}
