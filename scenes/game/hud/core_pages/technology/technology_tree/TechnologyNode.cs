using Godot;
using SunriseSunset;
using SunriseSunset.Definitions;
using System.Collections.Generic;

namespace SunriseSunset
{
	public partial class TechnologyNode : Node2D
	{
		[Signal] public delegate void SelectedStateChangedEventHandler(bool isSelect);

		[Export] private Sprite2D Icon;
		[Export] private float IconSize;
		[Export] private Button Button;
		[Export] private Timer DeliveryTimer;

		[ExportGroup("Unlock")]
		[Export] private Color LockingModulate;
		[Export] private Color UnlockingColor;

        [ExportGroup("Outline")]
        [Export] public float OutlineRadius;
		[Export] private Color UnlockedOutlineColor;
		[Export] private Color LockingOutlineColor;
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
				_resource.OnStateChanged += QueueRedraw;
				_resource.OnDeliverySuccessed += QueueRedraw;
				_resource.OnUnlocked += OnResearchCompleted;
                Icon.Texture = value.Icon;
				float scale = IconSize / Icon.Texture?.GetSize().X ?? 1.0f;
				Icon.Scale = new Vector2(scale, scale);
				Button.CustomMinimumSize = new(
					OutlineRadius * 2,
					OutlineRadius * 2
				);
            }
		}

		public Vector2 FrontierNodePosition
		{
			get => _frontierNodePosition;
			set
			{
				_frontierNodePosition = value;
				QueueRedraw();
			}
		}

		private bool _isHover = false;
		private bool _isSelected = false;
		private Technology _resource;
		private Build _researchBuilding;
		private Vector2 _frontierNodePosition;

        public override void _EnterTree()
        {
			Button.Pressed += () => IsSelected = !IsSelected;
			Button.MouseEntered += () => IsHover = true;
			Button.MouseExited += () => IsHover = false;
        }

        public override void _Draw()
        {
			Color outlineColor = _resource.State == Technology.LockState.Unlocked ?
				UnlockedOutlineColor : LockingOutlineColor;

            // 外轮廓
            DrawCircle(
				position: Vector2.Zero,
				radius: OutlineRadius,
				color: outlineColor,
				filled: false,
				width: OutlineWidth,
				antialiased: true
			);

			// 与前置节点的连接线
			DrawLine(
				from: Vector2.Zero.MoveToward(FrontierNodePosition, OutlineRadius),
				to: FrontierNodePosition.MoveToward(Vector2.Zero, OutlineRadius),
				color: outlineColor,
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
			if (_resource.State == Technology.LockState.Locking)
				Icon.Modulate = LockingModulate;
			else
				Icon.Modulate = Colors.White;

			// 解锁进度
			DrawArc(
				center: Vector2.Zero,
				radius: OutlineRadius,
				startAngle: -float.Pi / 2,
				endAngle: _resource.UnlockProgress * 2 * float.Pi - float.Pi / 2,
				pointCount: 64,
				color: UnlockingColor,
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
					antialiased: true
				);
			}
        }

		public void ResearchStart(Build building)
		{
			_researchBuilding = building;
			building.CurrentTechnology = _resource;
			_resource.StartUnlock();
			DeliveryTimer.Start();
		}

		public void OnDeliveryTimerTimeout()
		{
			if (_researchBuilding.ResearchDeduct(_resource))
			{
				_resource.DeliveryMaterials(_resource.NextDeliveryMaterial);
			}
		}

		public void OnResearchCompleted()
		{
			QueueRedraw();
			DeliveryTimer.Stop();
			_researchBuilding.CurrentTechnology = null;
			_researchBuilding = null;
		}

		public void ResearchCancel()
		{
			if (_researchBuilding != null)
			{
				DeliveryTimer.Stop();
				_researchBuilding.CurrentTechnology = null;
				_researchBuilding = null;
			}
		}
	}
}
