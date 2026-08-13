using Godot;

namespace SunriseSunset
{
    public partial class Menu : Control
    {
		[Export] private PackedScene SettingScene;
        private Control _settingsInstance;
        public override void _Ready()
        {
            ProcessMode = ProcessModeEnum.Always;
        }

        public void Open()
        {
            Show();
        }

        public void OnContinueButtonPressed()
        {
			Hide();
        }

        public void OnSettingsButtonPressed()
        {
            if (_settingsInstance == null)
            {
                _settingsInstance = SettingScene.Instantiate<Control>();
                AddChild(_settingsInstance);
                _settingsInstance.Hide();
            }
            if (_settingsInstance.Visible)
                _settingsInstance.Hide();
            else
                _settingsInstance.Show();
        }

        public void OnMainMenuButtonPressed()
		{
			
		}

        public void OnExitDesktopButtonPressed()
        {
            GetTree().Quit();
        }
    }
}