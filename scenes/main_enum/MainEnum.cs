// scenes/main_enum/MainEnum.cs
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
            if (!ConfigService.IsInitialized)
            {
                ConfigService.Initialize();
            }
            
            ApplyLoadedConfigs();
        }

        private void ApplyLoadedConfigs()
        {
            ConfigService.ApplyAllConfigs();
        }

        public void OpenPage(int pageIndex)
        {
            if (TabContainer != null)
                TabContainer.CurrentTab = pageIndex;
        }

        public void ShowMainEnum()
        {
            if (TabContainer != null)
                TabContainer.CurrentTab = MAIN_ENUM_PAGE_INDEX;
        }

        public void NewGame()
        {
            if (GameScene != null)
                GetTree().ChangeSceneToPacked(GameScene);
        }

        public void ContinueGame()
        {
            if (GameScene != null)
                GetTree().ChangeSceneToPacked(GameScene);
        }

        public void ExitGame()
        {
            GetTree().Quit();
        }
    }
}