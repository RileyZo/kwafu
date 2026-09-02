using Godot;
using Godot.Collections;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
    public partial class Explore : Control
    {
        [Export] public Vector2 ViewOffset;
        [Export] public Vector2 ViewZoom;
        [Export] public TaskListController TaskListController;
        [Export] public float MaxCreateTime = 180f;
        [Export] private PackedScene _popupScene;
        [Export] private PackedScene NoticeWindowScene;

        [ExportGroup("冷却时间")]
        [Export] public float CoolDownTime = 5f;
        [Export] private Timer _coolDownTimer;

        [ExportGroup("创建区域消耗")]
        [Export] private Dictionary<Good, int> _requiredGoods = new();

        private RegionsService _regionService;
        private NoticeService _noticeService;

        public override void _Ready()
        {
            _regionService = ServiceFinder.FindService<RegionsService>(this);
            _noticeService = ServiceFinder.FindService<NoticeService>(this);

            _coolDownTimer.WaitTime = CoolDownTime;

            var cameraService = ServiceFinder.FindService<CameraService>(this);
            VisibilityChanged += () =>
            {
                if (IsVisibleInTree())
                {
                    cameraService.LockTargetPosition(ViewOffset);
                    cameraService.ResetCameraZoom();
                    cameraService.SetCameraZoom(ViewZoom);
                }
            };
        }

        /// <summary>
        /// 创建新区域，并生成对应的探索任务
        /// </summary>
        public void CreateNewRegion()
        {
            if (_coolDownTimer.TimeLeft > 0)
            {
                return;
            }

            MigrationRegion currentRegion = _regionService.CurrentRegion;

            // 检查物资是否足够
            if (!currentRegion.HasEnoughGoods(_requiredGoods))
            {
                NoticeWindow notice = _noticeService.CreateNoticeWindow();
                notice.ShowNotice(
                    title: "物资不足",
                    message: "当前区域的物资不足，无法创建新区域"
                );
                return;
            }

            // 消耗物资
            foreach (var kvp in _requiredGoods)
            {
                currentRegion.TryRemoveGood(kvp.Key, kvp.Value);
            }

            float aliveRatio = (float)currentRegion.CurrentAliveTime / currentRegion.MaxAliveTime;
            float createTime = Mathf.Max(1f, MaxCreateTime * aliveRatio);

            _regionService.CreateRegion();
            TaskListController.CreateExploreTask(createTime);

            _coolDownTimer.Start(CoolDownTime);
        }
    }
}