using Godot;

namespace SunriseSunset
{
	public partial class MainUIController : Control
	{
        [Export] private Control MainMenuPage;
        [Export] private Control SettingsPage;
        [Export] private Control AboutPage;

        [Export] private Button ContinueButton;
        [Export] private Button NewGameButton;
        [Export] private Button SettingsButton;
        [Export] private Button AboutButton;
        [Export] private Button ExitButton;

        [Export] private Button SettingsBackButton;
        [Export] private Button AboutBackButton;

        [Export] private PackedScene GameScene;

        public override void _Ready()
        {
            ContinueButton.Pressed += OnContinuePressed;
            NewGameButton.Pressed += OnNewGamePressed;
            SettingsButton.Pressed += OnSettingsPressed;
            AboutButton.Pressed += OnAboutPressed;
            ExitButton.Pressed += OnExitPressed;

            SettingsBackButton.Pressed += OnSettingsBackPressed;
            AboutBackButton.Pressed += OnAboutBackPressed;

            ShowMainMenu();
        }

        private void ShowMainMenu()
        {
            MainMenuPage.Visible = true;
            SettingsPage.Visible = false;
            AboutPage.Visible = false;
        }

        private void ShowSettingsPage()
        {
            MainMenuPage.Visible = false;
            SettingsPage.Visible = true;
            AboutPage.Visible = false;
        }

        private void ShowAboutPage()
        {
            MainMenuPage.Visible = false;
            SettingsPage.Visible = false;
            AboutPage.Visible = true;
        }

        private void OnContinuePressed()
        {
            ChangeToGameScene();
        }

        private void OnNewGamePressed()
        {
            ChangeToGameScene();
        }

        private void OnSettingsPressed()
        {
            ShowSettingsPage();
        }

        private void OnAboutPressed()
        {
            ShowAboutPage();
        }

        private void OnExitPressed()
        {
            GetTree().Quit();
        }

        private void OnSettingsBackPressed()
        {
            ShowMainMenu();
        }

        private void OnAboutBackPressed()
        {
            ShowMainMenu();
        }

        private void ChangeToGameScene()
        {
            if (GameScene == null)
            {
                GD.PushError("GameScene 没有在 Inspector 中绑定。");
                return;
            }

            GetTree().ChangeSceneToPacked(GameScene);
        }
	}
}