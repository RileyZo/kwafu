using Godot;

namespace SunriseSunset
{
    public partial class MainEnum : Control
    {
        [Export] private TabContainer TabContainer;
        [Export] private PackedScene GameScene;

        private const int MAIN_ENUM_PAGE_INDEX = 0;

        public override void _Ready()
        {
            ApplyLoadedConfigs();
        }

        private void ApplyLoadedConfigs()
        {
            ConfigService.Instance.ApplyAllConfigs();
        }

        public void OpenPage(int pageIndex)
        {
            TabContainer.CurrentTab = pageIndex;
        }

        public void ShowMainEnum()
        {
            TabContainer.CurrentTab = MAIN_ENUM_PAGE_INDEX;
        }

        public void NewGame()
        {
            GetTree().ChangeSceneToPacked(GameScene);
        }

        public void ContinueGame()
        {
            GetTree().ChangeSceneToPacked(GameScene);
        }

        public void ExitGame()
        {
            GetTree().Quit();
        }
    }
}