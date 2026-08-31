using Godot;

namespace SunriseSunset
{
    public partial class Menu : Control
    {
        [Signal] public delegate void ClosedEventHandler();

		[Export] private Control SettingPage;
        [Export] private string MainMenuScenePath;

        public override void _EnterTree()
        {
            // 显示和隐藏时暂停或继续游戏
            VisibilityChanged += () =>
            {
                if (IsVisibleInTree())
                {
                    GetTree().Paused = true;
                }
                else
                {
                    GetTree().Paused = false;
                    EmitSignal(SignalName.Closed);
                }
            };
        }

        // 保存游戏
        public void OnSaveButtonPressed()
        {
            SaveService.SaveGame(out string _, false);
        }

        // 按下设置按钮时显示设置页面
        public void OnSettingsButtonPressed()
        {
            SettingPage.Show();
        }

        // 按下返回主菜单游戏时恢复暂停并切换到主菜单
        public void OnMainMenuButtonPressed()
		{
            GetTree().Paused = false;
			GetTree().ChangeSceneToFile(MainMenuScenePath);
		}

        // 按下退出到桌面按钮时取消暂停并退出游戏
        public void OnExitDesktopButtonPressed()
        {
            GetTree().Paused = false;
            GetTree().Quit();
        }
    }
}