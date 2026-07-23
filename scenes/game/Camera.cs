using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class Camera : Camera2D
	{
		[Signal]
		public delegate void CameraMovedEventHandler();//鼠标移动
		[Signal]
		public delegate void CameraZoomedEventHandler();//缩放
		[Signal]
		public delegate void CameraRotatedEventHandler();//旋转

		/// <summary>是否正在拖拽相机</summary>
		private bool _isDragging = false;
		/// <summary>拖拽起始鼠标【世界坐标】</summary>
		private Vector2 _dragStartMouseWorldPos;
		/// <summary>拖拽起始相机位置</summary>
		private Vector2 _dragStartCameraPosition;

		[Export] public bool DragWithLeftMouseButton = true;
		[Export] public bool DragWithRightMouseButton = true;
		[Export] public float ZoomSpeed = 1.1f;

		#region 自测用输入
		/*
		public override void _Input(InputEvent @event)
		{
			if (@event is InputEventMouseButton mouseButtonEvent)
			{
				if (mouseButtonEvent.ButtonIndex == MouseButton.WheelUp)
				{
					Vector2 mouseWorldPos = GetGlobalMousePosition();
					ZoomCamera(ZoomSpeed, mouseWorldPos);
					return;
				}
				if (mouseButtonEvent.ButtonIndex == MouseButton.WheelDown)
				{
					Vector2 mouseWorldPos = GetGlobalMousePosition();
					ZoomCamera(1f / ZoomSpeed, mouseWorldPos);
					return;
				}

				bool isDragButton = (DragWithLeftMouseButton && mouseButtonEvent.ButtonIndex == MouseButton.Left)
				                    || (DragWithRightMouseButton && mouseButtonEvent.ButtonIndex == MouseButton.Right);
				if (isDragButton)
				{
					if (mouseButtonEvent.Pressed)
					{
						_isDragging = true;
						_dragStartMouseWorldPos = GetGlobalMousePosition();
						_dragStartCameraPosition = Position;
					}
					else
					{
						_isDragging = false;
					}
				}
			}

			if (@event is InputEventMouseMotion mouseMotionEvent && _isDragging)
			{
				Vector2 currentWorldMouse = GetGlobalMousePosition();
				Vector2 worldDelta = currentWorldMouse - _dragStartMouseWorldPos;
				Position = _dragStartCameraPosition - worldDelta;
				EmitSignal(SignalName.CameraMoved);
			}
		}
		*/
		#endregion

		#region 标准公开输入接口
		/// <summary>开始拖拽相机</summary>
		/// <param name="mouseWorldPos">鼠标当前世界坐标</param>
		public void DragStart(Vector2 mouseWorldPos)
		{
			GD.Print(0);
			_isDragging = true;
			_dragStartMouseWorldPos = mouseWorldPos;
			_dragStartCameraPosition = Position;
		}

		/// <summary>拖拽移动相机</summary>
		/// <param name="mouseWorldPos">鼠标当前世界坐标</param>
		public void DragMove(Vector2 mouseWorldPos)
		{
			if (!_isDragging) return;
			GD.Print(1);
			Vector2 worldDelta = mouseWorldPos - _dragStartMouseWorldPos;
			Position = _dragStartCameraPosition - worldDelta;
			EmitSignal(SignalName.CameraMoved);
		}

		/// <summary>结束拖拽相机</summary>
		public void DragEnd()
		{
			_isDragging = false;
			GD.Print(2);
		}

		/// <summary>鼠标滚轮缩放</summary>
		/// <param name="factor">缩放系数，放大>1，缩小<1</param>
		/// <param name="mouseWorldPos">鼠标当前世界坐标</param>
		public void OnMouseZoom(float factor, Vector2 mouseWorldPos)
		{
			ZoomCamera(factor, mouseWorldPos);
		}
		#endregion

		/// <summary>执行相机缩放</summary>
		/// <param name="factor">缩放系数</param>
		/// <param name="mouseWorldPos">缩放点世界坐标</param>
		public void ZoomCamera(float factor, Vector2 mouseWorldPos)
		{
			Vector2 oldZoom = Zoom;
			Zoom *= new Vector2(factor, factor);
			Zoom = Zoom.Clamp(new Vector2(0.1f, 0.1f), new Vector2(8f, 8f));

			// 定点缩放位置校正
			Vector2 shift = mouseWorldPos * (oldZoom - Zoom) / Zoom;
			GlobalPosition += shift;

			EmitSignal(SignalName.CameraZoomed);
			if (_isDragging)
			{
				EmitSignal(SignalName.CameraMoved);
			}
		}

		/// <summary>旋转相机</summary>
		/// <param name="angle">旋转增量</param>
		public void RotateCamera(float angle)
		{
			Rotation += angle;
			EmitSignal(SignalName.CameraRotated);
			if (_isDragging)
			{
				EmitSignal(SignalName.CameraMoved);
			}
		}
	}
}