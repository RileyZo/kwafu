using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class SystemOverlay : TabContainer
	{
		public enum Page
		{
			Menu = 0,
			Techology = 1,
		}

		public void ShowPage(int pageIndex)
		{
			CurrentTab = pageIndex;
			Show();
			GetTree().Paused = true;            // 显示任何页面都暂停游戏
		}

		public void OnPageClose()
		{
			Hide();
			GetTree().Paused = false;			// 关闭页面时解除暂停状态
		}
	}
}
