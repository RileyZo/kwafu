using Godot;
using System.Collections.Generic;

namespace SunriseSunset
{
    public partial class Migration : Control
    {
        [Export] public Vector2 ViewZoom;
        [Export] private TreeManagement _treeManagement;

        private CameraService _cameraService;
        private RegionsService _regionsService;
        private NoticeService _noticeService;
        private bool _isFirstShow = true;

        private readonly HashSet<int> _boundRegionIds = new();
        private bool _hasOpenedMigrationPanel = false;
        private bool _initialTreeCreated = false;

        public override void _Ready()
        {
            _cameraService = ServiceFinder.FindService<CameraService>(this);
            _regionsService = ServiceFinder.FindService<RegionsService>(this);
            _noticeService = ServiceFinder.FindService<NoticeService>(this);

            _regionsService.RegionCreated += OnRegionCreated;
            _regionsService.RegionsListUpdated += OnRegionsListUpdated;
            _treeManagement.TreeManagementReady += OnTreeManagementReady;
            VisibilityChanged += OnVisibilityChanged;

            if (_treeManagement.IsTreeManagementReady())
            {
                OnTreeManagementReady();
            }

            OnVisibilityChanged();
        }

        public override void _ExitTree()
        {
            _regionsService.RegionCreated -= OnRegionCreated;
            _regionsService.RegionsListUpdated -= OnRegionsListUpdated;
            _treeManagement.TreeManagementReady -= OnTreeManagementReady;
            VisibilityChanged -= OnVisibilityChanged;
        }

        /// <summary>
        /// TreeManagement 就绪时调用，创建初始树。
        /// </summary>
        private void OnTreeManagementReady()
        {
            if (_hasOpenedMigrationPanel && !_initialTreeCreated)
            {
                CreateInitialTree();
            }
        }

        /// <summary>
        /// 区域列表更新时调用，创建初始树。
        /// </summary>
        private void OnRegionsListUpdated()
        {
            if (_hasOpenedMigrationPanel && !_initialTreeCreated)
            {
                CreateInitialTree();
            }
        }

        /// <summary>
        /// 面板可见性变化时调用。
        /// </summary>
        private void OnVisibilityChanged()
        {
            if (IsVisibleInTree())
            {
                OpenMigrationPanelForFirstTime();

                _cameraService.LockTargetPosition(Vector2.Zero);
                _cameraService.LockTargetShadow();
                _cameraService.ResetCameraZoom();
                _cameraService.SetCameraZoom(ViewZoom);
                if (_isFirstShow)
                {
                    _isFirstShow = false;
                    NoticeWindow window = _noticeService.CreateNoticeWindow();
                    window.ShowNotice(
                        title: "迁徙进度",
                        messages: ["你可以在迁徙进度面板中查看所有区域在背阳面的相对位置。",
                    "迁徙队伍出发后也会显示在此处，并实时显示在背阳面的相对迁徙进度。",
                    "迁徙队伍将从日出线附近出发，向日落线前进并依次在各个区域停留。",
                    "迁徙队伍在区域停留时，你可以切换到那个区域并在管理面板中让区域和迁徙队伍交换物资。"]);
                }
            }
            else
            {
                _cameraService.UnlockTargetShadow();
            }
        }

        /// <summary>
        /// 第一次打开迁徙面板时调用，创建初始树。
        /// </summary>
        private void OpenMigrationPanelForFirstTime()
        {
            if (_hasOpenedMigrationPanel)
            {
                return;
            }
            _hasOpenedMigrationPanel = true;

            if (_treeManagement.IsTreeManagementReady() && _regionsService.GetRegionsIds().Count > 0)
            {
                CreateInitialTree();
            }
        }

        /// <summary>
        /// 创建初始树，绑定到当前区域。
        /// </summary>
        private void CreateInitialTree()
        {
            if (_initialTreeCreated)
            {
                return;
            }
            MigrationRegion initialRegion = _regionsService.CurrentRegion;
            if (initialRegion != null)
            {
                BindRegionToTree(initialRegion);
                _initialTreeCreated = true;
            }
        }

        /// <summary>
        /// 将区域绑定到对应的树。
        /// </summary>
        private void BindRegionToTree(MigrationRegion region)
        {
            if (!_boundRegionIds.Add(region.Id))
            {
                return;
            }
            Tree tree = _treeManagement.SpawnTree(region);
            tree.Selected += OnTreeSelected;
        }

        /// <summary>
        /// 区域服务创建新区域时调用，为新区域生成树。
        /// </summary>
        private void OnRegionCreated(MigrationRegion region)
        {
            if (!_hasOpenedMigrationPanel)
            {
                return;
            }
            BindRegionToTree(region);
        }

        /// <summary>
        /// 树木被选中时调用，切换当前区域。
        /// </summary>
        private void OnTreeSelected(MigrationRegion region)
        {
            _regionsService.SelectRegion(region);
        }
    }
}