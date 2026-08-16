using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class MainFloatBar : PanelContainer
	{
		[Signal] public delegate void OpenSystemOverlayEventHandler(int pageIndex);
		[Signal] public delegate void CorePageSelectedEventHandler(int pageIndex);

		public void OnMenuButtonPressed() => EmitSignal(SignalName.OpenSystemOverlay, (int)SystemOverlay.Page.Menu);
		public void OnTechnologyButtonPressed() => EmitSignal(SignalName.OpenSystemOverlay, (int)SystemOverlay.Page.Techology);
		public void OnCorePageSelected(int pageIndex) => EmitSignal(SignalName.CorePageSelected, pageIndex);
    }
}
