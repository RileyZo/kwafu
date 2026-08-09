using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class MainFloatBar : PanelContainer
	{
		[Signal] public delegate void OpenMenuEventHandler();
		[Signal] public delegate void OpenTechnologyEventHandler();
		[Signal] public delegate void CorePageSelectedEventHandler(int pageIndex);

		public void OnMenuButtonPressed() => EmitSignal(SignalName.OpenMenu);
		public void OnTechnologyButtonPressed() => EmitSignal(SignalName.OpenTechnology);
		public void OnCorePageSelected(int pageIndex) => EmitSignal(SignalName.CorePageSelected, pageIndex);
    }
}
