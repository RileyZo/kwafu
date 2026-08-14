using Godot;

namespace SunriseSunset
{
    public partial class Menu : Control
    {
		[Export] private PackedScene SettingScene;
        private Control _settingsInstance;
        private const string MainMenuScenePath = "res://scenes/main_menu/MainMenu.tscn";
            
        public override void _Ready()
        {
            ProcessMode = ProcessModeEnum.Always;
            
        }

        public void Open()
        {
            Show();
            GetTree().Paused = true;
        }

        public void OnContinueButtonPressed()
        {
			Hide();
            GetTree().Paused = false;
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
            GetTree().Paused = false;
			 GetTree().ChangeSceneToFile(MainMenuScenePath);
		}

        public void OnExitDesktopButtonPressed()
        {
            GetTree().Paused = false;
            GetTree().Quit();
        }
    }
}