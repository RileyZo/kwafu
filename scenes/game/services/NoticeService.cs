using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	[GlobalClass]
	public partial class NoticeService : Node
	{
		[Signal] public delegate void NoticeShownEventHandler(NoticeWindow window);

		[Export] public PackedScene NoticeWindowScene;

		private NoticeWindow _currentNoticeWindow;

        /// <summary>
        /// 显示通知窗口
        /// </summary>
        /// <returns>已经添加到节点树的通知窗口</returns>
        public NoticeWindow CreateNoticeWindow()
		{
			if (_currentNoticeWindow != null)
			{
				_currentNoticeWindow.Close();
			}

			NoticeWindow window = NoticeWindowScene.Instantiate<NoticeWindow>();
			EmitSignal(SignalName.NoticeShown, window);
			return window;
        }
    }
}
