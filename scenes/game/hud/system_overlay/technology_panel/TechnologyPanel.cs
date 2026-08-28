using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class TechnologyPanel : Control
	{
		[Signal] public delegate void ClosedEventHandler();
		[Signal] public delegate void ClickedSpaceEventHandler();

		[Export] private ScrollContainer ScrollContainer;
		[Export] private int ClickedSpaceJudgment;

		// 开始拖动时，拖动容器的拖动值
		private Vector2I _dragStartScroll;
		private ulong _dragStartTime; 

		// 打开页面
		public void Open()
		{
			Show();
		}

		// 关闭页面
		public void Close()
		{
			EmitSignal(SignalName.Closed);
		}

		// 开始拖动时记录初始位置
		public void OnDragStart()
		{
			_dragStartScroll = new Vector2I(
				ScrollContainer.ScrollHorizontal,
				ScrollContainer.ScrollVertical
			);

			_dragStartTime = Time.GetTicksMsec();
		}

		// 拖动时根据拖动偏移和初始位置计算当前位置
		public void OnDragMove(Vector2 offset)
		{
			ScrollContainer.ScrollHorizontal = _dragStartScroll.X - (int)offset.X;
			ScrollContainer.ScrollVertical = _dragStartScroll.Y - (int)offset.Y;
		}

		// 拖动结束时判断是否符合单机空白
		public void OnDragEnd()
		{
			ulong currentTime = Time.GetTicksMsec();
			if (currentTime -  _dragStartTime < (ulong)ClickedSpaceJudgment)
			{
				EmitSignal(SignalName.ClickedSpace);
			}
        }
	}
}
