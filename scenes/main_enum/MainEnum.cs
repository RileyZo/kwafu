using Godot;

namespace SunriseSunset
{
    public partial class MainEnum : Control
    {
        [Export] private TabContainer TabContainer;
        [Export] private PackedScene GameScene;

        private const int MAIN_ENUM_PAGE_INDEX = 0;

        /// <summary>
        /// 打开页面。页面的Index可以在<see cref="TabContainer"/>中通过TabIndex查询到。
        /// </summary>
        /// <param name="pageIndex">页面的下标</param>
        public void OpenPage(int pageIndex)
        {
            TabContainer.CurrentTab = pageIndex;
        }

        public void ShowMainEnum() => TabContainer.CurrentTab = MAIN_ENUM_PAGE_INDEX;

        public void NewGame() => GetTree().ChangeSceneToPacked(GameScene);

        // 存档系统做好前继续游戏当作新游戏处理
        public void ContinueGame() => GetTree().ChangeSceneToPacked(GameScene);

        public void ExitGame() => GetTree().Quit();
    }
}