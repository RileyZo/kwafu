using Godot;

namespace SunriseSunset
{
    public partial class SettingsPageController : Control
    {
        [Signal] public delegate void PageClosedEventHandler();

        [Export] private OptionButton DisplayModeOptionButton;

        public override void _Ready()
        {
            SetupOptions();
            RefreshCurrentMode();

            if (DisplayModeOptionButton != null)
                DisplayModeOptionButton.ItemSelected += OnDisplayModeSelected;
        }

        private void SetupOptions()
        {
            if (DisplayModeOptionButton == null)
                return;

            DisplayModeOptionButton.Clear();
            DisplayModeOptionButton.AddItem("窗口", 0);
            DisplayModeOptionButton.AddItem("全屏", 1);
        }

        private void RefreshCurrentMode()
        {
            if (DisplayModeOptionButton == null)
                return;

            var mode = DisplayServer.WindowGetMode();
            DisplayModeOptionButton.Select(mode == DisplayServer.WindowMode.Fullscreen ? 1 : 0);
        }

        private void OnDisplayModeSelected(long index)
        {
            if (index == 0)
                DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
            else if (index == 1)
                DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
        }

        public void OnBackButtonPressed() => EmitSignal(SignalName.PageClosed);
    }
}