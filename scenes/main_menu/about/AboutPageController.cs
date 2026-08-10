using Godot;

namespace SunriseSunset
{
    public partial class AboutPageController : Control
    {
        [Signal] public delegate void PageClosedEventHandler();

        public void OnBackButtonPressed() => EmitSignal(SignalName.PageClosed);
    }
}