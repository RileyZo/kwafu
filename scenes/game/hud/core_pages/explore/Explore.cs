using Godot;
using Godot.Collections;
using SunriseRunset;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
    public partial class Explore : Control
    {
        [Export] private PackedScene _noticeWindowScene;
        [Export] public Vector2 ViewOffset;
        [Export] public Vector2 ViewZoom;

        [ExportGroup("Config")]
        [Export] private float _firstCoolTime = 600f;
        [Export] private float _maxCreateTime = 180f;
        [Export] private Timer _updateTimer;
        [Export] private Timer _cooldownTimer;

        [ExportGroup("Data Show")]
        [Export] private Dictionary<Good, int> _preparationGoods = new();
        [Export] private Label _regionIdLabel;
        [Export] private Label _countdownLabel;
        [Export] private Label _logitudeLabel;
        [Export] private Button _createButton;
        [Export] private GoodList _preparationGoodsDisplay;

        private RegionsService _regionService;
        private NoticeService _noticeService;
        private float _currentCreateTime;
        private float _currentFirstCoolTime;

        private bool _isCreating = false;
        private bool _isFirstTimeCooling = false;
        private bool _isFirstShow = true;

        public override void _Ready()
        {
            _regionService = ServiceFinder.FindService<RegionsService>(this);
            _noticeService = ServiceFinder.FindService<NoticeService>(this);

            _updateTimer.Timeout += OnUpdateTimerTick;
            _cooldownTimer.Timeout += OnCooldownTick;

            _updateTimer.Start();

            _regionService.CurrentRegionChanged += OnCurrentRegionChanged;
            _regionService.RegionsListUpdated += OnRegionsListUpdated;

            _preparationGoodsDisplay.ShowGoodsAndCount(_preparationGoods);
            
            _currentFirstCoolTime = _firstCoolTime;
            _isFirstTimeCooling = true;
            _cooldownTimer.Start();

            UpdateRegionDisplay();
            UpdateCountdownDisplay();
            UpdateButtonState();

            var cameraService = ServiceFinder.FindService<CameraService>(this);
            VisibilityChanged += () =>
            {
                if (IsVisibleInTree())
                {
                    cameraService.LockTargetPosition(ViewOffset);
                    cameraService.UnlockTargetRotation();
                    cameraService.UnlockTargetShadow();
                    cameraService.ResetCameraZoom();
                    cameraService.SetCameraZoom(ViewZoom);
                    if (_isFirstShow)
                    {
                        _isFirstShow = false;
                        NoticeWindow window = _noticeService.CreateNoticeWindow();
                        window.ShowNotice(
                            title: "区域探索",
                            messages: ["你可以在区域探索界面消耗资源组件探索队伍，探索并创建新区域。",
                        "探索队伍将从当前区域出发，前往日落先附近寻找新迁徙树并定居。"]);
                    }
                }
            };
        }

        public override void _ExitTree()
        {
            _regionService.CurrentRegionChanged -= OnCurrentRegionChanged;
            _regionService.RegionsListUpdated -= OnRegionsListUpdated;
        }

        /// <summary>
        /// 当前区域变更时调用，更新UI显示。
        /// </summary>
        private void OnCurrentRegionChanged(MigrationRegion region)
        {
            UpdateRegionDisplay();
            if (!_isCreating && !_isFirstTimeCooling)
            {
                UpdateCountdownDisplay();
                UpdateButtonState();
            }
        }

        /// <summary>
        /// 区域列表更新时调用，更新倒计时显示。
        /// </summary>
        private void OnRegionsListUpdated()
        {
            if (!_isCreating && !_isFirstTimeCooling)
            {
                UpdateCountdownDisplay();
            }
        }

        /// <summary>
        /// 更新计时器触发时调用，更新倒计时和按钮状态。
        /// </summary>
        private void OnUpdateTimerTick()
        {
            if (_isCreating || _isFirstTimeCooling)
            {
                return;
            }
            UpdateLogitudeDisplay();
            UpdateCountdownDisplay();
            UpdateButtonState();
        }

        /// <summary>
        /// 冷却计时器触发时调用，减少创建冷却时间并更新UI。
        /// </summary>
        private void OnCooldownTick()
        {
            if (_isFirstTimeCooling)
            {
                _currentFirstCoolTime -= 1f;
                if (_currentFirstCoolTime <= 0f)
                {
                    _currentFirstCoolTime = 0f;
                    _isFirstTimeCooling = false;
                    _cooldownTimer.Stop();
                    UpdateButtonState();
                }
                UpdateButtonState();
                return;
            }

            if (_isCreating)
            {
                _currentCreateTime -= 1f;
                if (_currentCreateTime <= 0f)
                {
                    _currentCreateTime = 0f;
                    _isCreating = false;
                    _cooldownTimer.Stop();
                    UpdateCountdownDisplay();
                }
                UpdateCountdownDisplay();
                UpdateButtonState();
            }
        }

        /// <summary>
        /// 根据当前区域存活时间计算创建新区域所需的时间。
        /// </summary>
        private float CalculateCreateTime()
        {
            MigrationRegion currentRegion = _regionService.CurrentRegion;
            if (currentRegion.MaxAliveTime <= 0)
            {
                return _maxCreateTime;
            }
            float aliveRatio = (float)currentRegion.CurrentAliveTime / currentRegion.MaxAliveTime;
            return Mathf.Max(1f, _maxCreateTime * aliveRatio);
        }

        /// <summary>
        /// 创建按钮点击处理，消耗物资创建新区域。
        /// </summary>
        public void OnCreateButtonPressed()
        {
            if (_isCreating || _isFirstTimeCooling)
            {
                return;
            }
            MigrationRegion currentRegion = _regionService.CurrentRegion;

            if (!currentRegion.HasEnoughGoods(_preparationGoods))
            {
                NoticeWindow notice = _noticeService.CreateNoticeWindow();
                notice.ShowNotice(
                    title: "物资不足",
                    message: "当前区域的物资不足，无法创建新区域"
                );
                return;
            }

            foreach (var kvp in _preparationGoods)
            {
                currentRegion.TryRemoveGood(kvp.Key, kvp.Value);
            }

            _currentCreateTime = CalculateCreateTime();
            _regionService.CreateRegion();

            _isCreating = true;
            _cooldownTimer.Start();

            UpdateCountdownDisplay();
            UpdateButtonState();
        }

        /// <summary>
        /// 更新当前区域ID显示。
        /// </summary>
        private void UpdateRegionDisplay()
        {
            MigrationRegion region = _regionService.CurrentRegion;
            _regionIdLabel.Text = $"区域 {region.Id}";
        }

        private void UpdateLogitudeDisplay()
        {
            MigrationRegion region = _regionService.CurrentRegion;
            float longitude = region.CurrentAliveTime / region.MaxAliveTime * 180.0f;
            _logitudeLabel.Text = $"{longitude:F2}°";
        }

        /// <summary>
        /// 更新倒计时显示，显示创建中或预计用时。
        /// </summary>
        private void UpdateCountdownDisplay()
        {
            if (_isCreating && _currentCreateTime > 0)
            {
                _countdownLabel.Text = $"创建中: {Mathf.CeilToInt(_currentCreateTime)}s";
            }
            else if (_isFirstTimeCooling && _currentFirstCoolTime > 0)
            {
                _countdownLabel.Text = "准备中: 请耐心等待";
            }
            else
            {
                float estimatedTime = CalculateCreateTime();
                _countdownLabel.Text = $"预计用时: {Mathf.CeilToInt(estimatedTime)}s";
            }
        }

        /// <summary>
        /// 更新创建按钮状态，冷却期间禁用并显示剩余时间。
        /// </summary>
        private void UpdateButtonState()
        {
            if (_isFirstTimeCooling && _currentFirstCoolTime > 0)
            {
                _createButton.Disabled = true;
                _createButton.Text = $"创建新区域 冷却：{Mathf.CeilToInt(_currentFirstCoolTime)}s";
                return;
            }

            if (_isCreating && _currentCreateTime > 0)
            {
                _createButton.Disabled = true;
                _createButton.Text = $"创建新区域 冷却：{Mathf.CeilToInt(_currentCreateTime)}s";
                return;
            }

            _createButton.Disabled = false;
            _createButton.Text = "创建新区域";
        }
    }
}