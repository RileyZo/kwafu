using Godot;
using SunriseSunset;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
	public partial class TechnologyNode : Control
	{
		[Signal] public delegate void SelectedStateChangedEventHandler(bool isSelect);

        [Export] private TextureRect Icon;

        [ExportGroup("Outline")]
        [Export] private float OutlineRadius;
		[Export] private Color OutlineColor;
		[Export] private float OutlineWidth;

		[ExportGroup("Hover")]
		[Export] private Color HoverColor;
		[Export] private float SelectRadius;
		[Export] private Color SelectColor;
		[Export] private float SelectWidth;

		public bool IsHover
		{
			get => _isHover;
			set
			{
				_isHover = value;
				QueueRedraw();
			}
		}

		public bool IsSelected
		{
			get => _isSelected;
			set
			{
				_isSelected = value;
				EmitSignal(SignalName.SelectedStateChanged, value);
				QueueRedraw();
			}
		}

		private Vector2 _predecessorNodePosition;

		private bool _isHover = false;
		private bool _isSelected = false;

        public override void _EnterTree()
        {
			MouseEntered += () => IsHover = true;
			MouseExited += () => IsHover = false;
        }

        public override void _Draw()
        {
			// 外轮廓
			DrawCircle(
				position: Vector2.Zero,
				radius: OutlineRadius,
				color: OutlineColor,
				filled: false,
				width: OutlineWidth,
				antialiased: true
			);

			// 连接线
			DrawLine(
				from: Vector2.Zero.MoveToward(_predecessorNodePosition, OutlineRadius),
				to: _predecessorNodePosition.MoveToward(Vector2.Zero, OutlineRadius),
				color: OutlineColor,
				width: OutlineWidth,
				antialiased: false
			);

			// 悬浮提示
			if (_isHover)
			{
				DrawCircle(
					position: Vector2.Zero,
					radius: OutlineRadius,
					color: HoverColor,
					filled: true
				);
			}

			// 选中框
			if (_isSelected)
			{
				DrawCircle(
					position: Vector2.Zero,
					radius: SelectRadius,
					color: SelectColor,
					filled: false,
					width: SelectWidth,
					antialiased: true
				);

				Vector2 target = new(-10000, 0);
				DrawLine(
					from: Vector2.Zero.MoveToward(target, SelectRadius),
					to: target,
					color: SelectColor,
					width: SelectWidth,
					antialiased: false
				);
			}
        }

		public void UpdateLine(Vector2 predecessorNodePosition)
		{
			_predecessorNodePosition = predecessorNodePosition;
			QueueRedraw();
		}

		public void ApplyTechnologyRescource(Technology resource)
		{
			Icon.Texture = resource.Icon;
		}

		public void OnButtonPressed() => IsSelected = !IsSelected;
	}
}
