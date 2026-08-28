using Godot;
using SunriseSunset;
using SunriseSunset.Definitions;
using System.Collections.Generic;

namespace SunriseSunset
{
	public partial class TechnologyNode : Control
	{
		[Signal] public delegate void SelectedStateChangedEventHandler(bool isSelect);

        [Export] private TextureRect Icon;

		[ExportGroup("Unlock")]
		[Export] private Color LockingModulate;
		[Export] private Color UnlockColor;

        [ExportGroup("Outline")]
        [Export] public float OutlineRadius;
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

		public Technology Resource
		{
			get => _resource;
			set
			{
				_resource = value;
                Icon.Texture = value.Icon;
            }
		}

		private bool _isHover = false;
		private bool _isSelected = false;
		private Technology _resource;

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

			// 未解锁的染色
			if (_resource.IsLocking) Icon.SelfModulate = LockingModulate;
			else Icon.SelfModulate = Colors.White;

			// 解锁进度
			DrawArc(
				center: Vector2.Zero,
				radius: OutlineRadius,
				startAngle: -float.Pi / 2,
				endAngle: _resource.UnlockProgress * 2 * float.Pi - float.Pi / 2,
				pointCount: 64,
				color: UnlockColor,
				width: OutlineWidth,
				antialiased: true
			);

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

		public void OnButtonPressed() => IsSelected = !IsSelected;
	}
}
