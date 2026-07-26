using Godot;

namespace SunriseSunset
{
    public partial class MainEnum : Control
    {
        /// <summary>
        /// 包含各个页面的<see cref="Godot.TabContainer"/>。
        /// </summary>
        [Export] private TabContainer TabContainer;

        /// <summary>
        /// 游戏场景的<see cref="Godot.PackedScene"/>;
        /// </summary>
        [Export] private PackedScene GameScene;

        private const int MAIN_ENUM_PAGE_INDEX = 0;

        public void OpenPage(int pageIndex)
        {
            TabContainer.CurrentTab = pageIndex;
        }

        /// <summary>
        /// 显示主菜单栏。
        /// </summary>
        public void ShowMainEnum() => TabContainer.CurrentTab = MAIN_ENUM_PAGE_INDEX;

        /// <summary>
        /// 打开新游戏。
        /// </summary>
        public void NewGame() => GetTree().ChangeSceneToPacked(GameScene);

        /// <summary>
        /// 继续游戏。目前暂时作为打开新游戏处理。
        /// </summary>
        public void ContinnueGame() => GetTree().ChangeSceneToPacked(GameScene);

        /// <summary>
        /// 退出游戏。
        /// </summary>
        public void ExitGame() => GetTree().Quit();
    }
}