using Godot;

namespace SunriseSunset
{
    public partial class MainEnum : Control
    {
        [Export] private TabContainer TabContainer;
        
        [Export] private Button ContinueButton;
        [Export] private Button NewGameButton;
        [Export] private Button SettingsButton;
        [Export] private Button AboutButton;
        [Export] private Button ExitButton;
        
        [Export] private PackedScene GameScene;

        public override void _Ready()
        {
            
            if (ContinueButton != null)
                ContinueButton.Pressed += OnContinuePressed;

            if (NewGameButton != null)
                NewGameButton.Pressed += OnNewGamePressed;

            if (SettingsButton != null)
                SettingsButton.Pressed += OnSettingsPressed;

            if (AboutButton != null)
                AboutButton.Pressed += OnAboutPressed;

            if (ExitButton != null)
                ExitButton.Pressed += OnExitPressed;

            if (TabContainer != null)
                TabContainer.CurrentTab = 0;
        }

        private void SwitchToTab(int tabIndex)
        {
            if (TabContainer != null)
                TabContainer.CurrentTab = tabIndex;
        }

        private void OnAboutPressed()
        {
            SwitchToTab(1);
        }

        private void OnSettingsPressed()
        {
            SwitchToTab(2);
        }

        private void OnContinuePressed()
        {
            ChangeToGameScene();
        }

        private void OnNewGamePressed()
        {
            ChangeToGameScene();
        }

        private void OnExitPressed()
        {
            GetTree().Quit();
        }

        private void ChangeToGameScene()
        {
            if (GameScene == null)
                return;
            GetTree().ChangeSceneToPacked(GameScene);
        }
    }
}