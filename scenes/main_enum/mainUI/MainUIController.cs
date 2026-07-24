using Godot;

namespace SunriseSunset
{
    public partial class MainUIController : Control
    {
        [Export] private Control MainMenuPage;

        [Export] private Button ContinueButton;
        [Export] private Button NewGameButton;
        [Export] private Button SettingsButton;
        [Export] private Button AboutButton;
        [Export] private Button ExitButton;

        [Export] private PackedScene GameScene;
        [Export] private PackedScene SettingsScene;
        [Export] private PackedScene AboutScene;

        public override void _Ready()
        {
            if (ContinueButton != null)
            {
                ContinueButton.Pressed += OnContinuePressed;
            }

            if (NewGameButton != null)
            {
                NewGameButton.Pressed += OnNewGamePressed;
            }

            if (SettingsButton != null)
            {
                SettingsButton.Pressed += OnSettingsPressed;
            }

            if (AboutButton != null)
            {
                AboutButton.Pressed += OnAboutPressed;
            }

            if (ExitButton != null)
            {
                ExitButton.Pressed += OnExitPressed;
            }

            ShowMainMenu();
        }

        private void ShowMainMenu()
        {
            if (MainMenuPage != null)
            {
                MainMenuPage.Visible = true;
            }
        }

        private void OnContinuePressed()
        {
            ChangeToScene(GameScene);
        }

        private void OnNewGamePressed()
        {
            ChangeToScene(GameScene);
        }

        private void OnSettingsPressed()
        {
            ChangeToScene(SettingsScene);
        }

        private void OnAboutPressed()
        {
            ChangeToScene(AboutScene);
        }

        private void OnExitPressed()
        {
            GetTree().Quit();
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