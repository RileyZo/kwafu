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

		public Technology Resource { get; private set; }

		private Vector2 _predecessorNodePosition;

        public override void _Draw()
        {
			DrawCircle(
				position: Vector2.Zero,
				radius: Radius,
				color: Color,
				filled: false,
				width: Width,
				antialiased: false
			);

			DrawLine(
				from: Vector2.Zero.MoveToward(_predecessorNodePosition, Radius),
				to: _predecessorNodePosition.MoveToward(Vector2.Zero, Radius),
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

		public void ApplyTechnologyRescource(Technology resource)
		{
			Resource = resource;
			Icon.Texture = Resource.Icon;
		}
	}
}
