using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class TechnologyPanel : Control
	{
		[Signal] public delegate void ClosedEventHandler();
		[Signal] public delegate void ClickedSpaceEventHandler();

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
	}
}
