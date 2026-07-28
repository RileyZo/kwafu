using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	[GlobalClass]
	public partial class MouseDragComponent : Node
	{
		[Signal] public delegate void DragStartEventHandler();
		[Signal] public delegate void DragEndEventHandler();
		[Signal] public delegate void DragMoveEventHandler(Vector2 mouseOffset);

		[Export] public MouseButton DragKey = MouseButton.Left;

		private bool _isDragging = false;
		private Vector2 _dragStartMousePosition;

		/// <summary>
		/// 处理输入事件。根据输入事件更新拖拽状态和发出拖拽信号。
		/// </summary>
		/// <param name="event"></param>
		public void HandleInput(InputEvent @event)
		{
			// 若是鼠标点击，则更新拖拽开始和结束状态
			if (@event is InputEventMouseButton mouseButton && mouseButton.ButtonIndex == DragKey)
			{
				if (mouseButton.Pressed)
				{
					_dragStartMousePosition = mouseButton.GlobalPosition;
					_isDragging = true;
					EmitSignal(SignalName.DragStart);
				}
				else
				{
					_isDragging = false;
					EmitSignal(SignalName.DragEnd);
				}
			}

			// 若是鼠标移动且正在拖拽，则发出拖动信号
			if (@event is InputEventMouseMotion mouseMotion && _isDragging)
			{
				Vector2 mouseOffset = mouseMotion.GlobalPosition - _dragStartMousePosition;
				EmitSignal(SignalName.DragMove, mouseOffset);
			}
		}
	}
}
