using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class MainFloatBar : PanelContainer
	{
		[Signal] public delegate void ShowMenuEventHandler();
		[Signal] public delegate void CorePageSelectedEventHandler(int pageIndex);

		public void OnMenuButtonPressed() => EmitSignal(SignalName.ShowMenu);
		public void OnCorePageSelected(int pageIndex) => EmitSignal(SignalName.CorePageSelected, pageIndex);
    }
}
