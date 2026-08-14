using Godot;

namespace SunriseSunset
{
    public partial class Menu : Control
    {
        [Signal] public delegate void ShowSettingButtonPressedEventHandler();

		[Export] private PackedScene SettingScene;
        [Export] private string MainMenuScenePath;

        // 打开菜单时暂停游戏
        public void Open()
        {
            Show();
            GetTree().Paused = true;
        }

        // 按下继续游戏按钮时关闭菜单并取消暂停
        public void OnContinueButtonPressed()
        {
			Hide();
            GetTree().Paused = false;
        }

        // 按下设置按钮时显示设置页面
        public void OnSettingsButtonPressed()
        {
            EmitSignal(SignalName.ShowSettingButtonPressed);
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