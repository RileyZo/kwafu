using Godot;
using SunriseSunset;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
	public partial class TechnologyPanel : Control
	{
        [Export] private TechnologyContainer TechnologyContainer;
        private NoticeService _noticeService;
        private bool _isFirstShow = true;

        public override void _EnterTree()
        {
            CameraService cameraService = ServiceFinder.FindService<CameraService>(this);
            _noticeService = ServiceFinder.FindService<NoticeService>(this);
            VisibilityChanged += () =>
            {
                if (IsVisibleInTree())
                {
                    cameraService.LockTargetPosition(Vector2.Zero);
                    cameraService.LockTargetRotation();
                    cameraService.SetCameraZoom(Vector2.One);
                    if (_isFirstShow)
                    {
                        _isFirstShow = false;
                        NoticeWindow window = _noticeService.CreateNoticeWindow();
                        window.ShowNotice(
                            title: "科技面板",
                            messages: ["你可以在科技面板中查和研究科技。",
                        "每个科技都需要特定的研究所建筑。",
                        "研究所消耗哪个区域的物资取决于在下拉框中选中的建筑所处的区域。"]);
                    }
                }
                else
                {
                    cameraService.UnlockTargetPosition();
                    cameraService.UnlockTargetRotation();
                }
            };
        }

        public void OnOpenTechnologyPanel(Technology technology)
        {
            Show();
            TechnologyContainer.SelectTechnologyNode(technology);
        }
	}
}
