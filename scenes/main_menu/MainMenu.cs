using Godot;

namespace SunriseSunset
{
    public partial class MainMenu : Control
    {
        [Signal] public delegate void RepeatCountChangedEventHandler(int count);
        [Signal] public delegate void ViewSizeChangedEventHandler(Vector2I size);

        [Export] private TabContainer TabContainer;
        [Export] private PackedScene GameScene;
        [Export] private Vector2 TextureSize;

        private const int MAIN_ENUM_PAGE_INDEX = 0;

        public override void _EnterTree()
        {
            // 更改大小时调整SubViewport的大小和视差滚动背景层的重复次数
            Resized += () =>
            {
                int count = Mathf.CeilToInt(Size.X / TextureSize.X) + 1;
                EmitSignal(SignalName.RepeatCountChanged, count);
                EmitSignal(SignalName.ViewSizeChanged, new Vector2I((int)Size.X, (int)TextureSize.Y));
            };
        }

        /// <summary>
        /// 打开页面。页面的Index可以在<see cref="TabContainer"/>中通过TabIndex查询到。
        /// </summary>
        /// <param name="pageIndex">页面的下标</param>
        public void OpenPage(int pageIndex)
        {
            TabContainer.CurrentTab = pageIndex;
        }

        public void ShowMainMenu() => TabContainer.CurrentTab = MAIN_ENUM_PAGE_INDEX;

        public void NewGame() => GetTree().ChangeSceneToPacked(GameScene);

        // 存档系统做好前继续游戏当作新游戏处理
        public void ContinueGame() => GetTree().ChangeSceneToPacked(GameScene);

        public void ExitGame() => GetTree().Quit();
    }
}