using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class Popup : PopupPanel
	{
		[Signal] public delegate void KnownEventHandler();
		[Export] private Button KnowButton;
		private void OnKnowPressed()
        {
            EmitSignal(SignalName.Known);
            Hide();
        }
	}
}
