using Godot;

namespace SunriseSunset
{
    public partial class SettingsPageController : Control
    {
        [Export] private OptionButton DisplayModeOptionButton;
        [Export] private Button BackButton;
        [Export] private PackedScene MainMenuScene;

        public override void _Ready()
        {
            SetupOptions();
            RefreshCurrentMode();

            if (DisplayModeOptionButton != null)
            {
                DisplayModeOptionButton.ItemSelected += OnDisplayModeSelected;
            }

            if (BackButton != null)
            {
                BackButton.Pressed += OnBackPressed;
            }
        }

        private void SetupOptions()
        {
            if (DisplayModeOptionButton == null)
            {
                return;
            }

            DisplayModeOptionButton.Clear();
            DisplayModeOptionButton.AddItem("窗口", 0);
            DisplayModeOptionButton.AddItem("全屏", 1);
        }

        private void RefreshCurrentMode()
        {
            if (DisplayModeOptionButton == null)
            {
                return;
            }

            var mode = DisplayServer.WindowGetMode();

            if (mode == DisplayServer.WindowMode.Fullscreen)
            {
                DisplayModeOptionButton.Select(1);
            }
            else
            {
                DisplayModeOptionButton.Select(0);
            }
        }

        private void OnDisplayModeSelected(long index)
        {
            if (index == 0)
            {
                DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
            }
            else if (index == 1)
            {
                DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
            }
        }

        private void OnBackPressed()
        {
            ChangeToScene(MainMenuScene);
        }

        private void ChangeToScene(PackedScene targetScene)
        {
            if (targetScene == null)
            {
                return;
            }

            GetTree().ChangeSceneToPacked(targetScene);
        }
    }
}