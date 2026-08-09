using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class TechnologyPanel : Control
	{
		[Signal] public delegate void ClosedEventHandler();

		public void Open()
		{
			Show();
		}

		public void Close()
		{
			Hide();
			EmitSignal(SignalName.Closed);
		}
	}
}
