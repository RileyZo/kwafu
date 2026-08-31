using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class StarMap : Control
	{
        [Export] private StarMapFloatBar _floatBar;
        [Export] private Label _currentZoomLabel;
        [Export] private Label _lockPositionPrompt;
        [Export] private Label _lockPositionInfo;
        [Export] private Label _lockRotationPrompt;
        [Export] private Label _lockShadowPrompt;
        [Export] private Label _lockRotationInfo;
        [Export] private float _infoUpdateTime;

        private CameraService _cameraService;

        private Timer _lockPositionUpdateTimer;
        private Timer _lockRotationUpdateTimer;

        public override void _EnterTree()
        {
            // 获取摄像机服务
            _cameraService = ServiceFinder.FindService<CameraService>(this);

            // 与悬浮栏共享可见性
            VisibilityChanged += () => _floatBar.Visible = Visible;

            // 摄像机服务的锁定状态变化时，更新悬浮栏按钮状态
            _cameraService.ZoomChanged += (value) => _currentZoomLabel.Text = $"缩放：{value.X:F2}";
            _cameraService.LockPositionChanged += OnLockPositionStateChanged;
            _cameraService.LockRotationChanged += OnLockRotationStateChanged;
            _cameraService.LockShadowChanged += OnLockShadowStateChanged;

            // 初始化位置更新计时器
            _lockPositionUpdateTimer = new Timer();
            _lockPositionUpdateTimer.WaitTime = _infoUpdateTime;
            _lockPositionUpdateTimer.Timeout += () =>
            {
                Vector2 targetPosition = _cameraService.TargetPositionGetter();
                _lockPositionInfo.Text = $"位置：{targetPosition.X}, {targetPosition.Y}";
            };
            AddChild(_lockPositionUpdateTimer);

            // 初始化旋转更新计时器
            _lockRotationUpdateTimer = new Timer();
            _lockRotationUpdateTimer.WaitTime = _infoUpdateTime;
            _lockRotationUpdateTimer.Timeout += () =>
            {
                _lockRotationInfo.Text = $"旋转：{_cameraService.TargetRotationGetter()}";
            };
            AddChild(_lockRotationUpdateTimer);

            // 连接悬浮栏按钮信号
            _floatBar.LockPositionButton.Toggled += LockPositionToggled;
            _floatBar.LockRotationButton.Toggled += LockRotationToggled;
            _floatBar.LockShadowButton.Toggled += LockShadowToggled;
            _floatBar.PauseButton.Toggled += Pause;
            _floatBar.FastForwardButton.Pressed += FastForward;
            _floatBar.RewindButton.Pressed += Rewind;

            // 根据可见性调整摄像头偏移
            VisibilityChanged += () =>
            {
                if (IsVisibleInTree())
                {
                    _cameraService.LockTargetPosition(Vector2.Zero);
                }
            };
        }

        public override void _Ready()
        {
            // 初始时自动锁定行星位置
            _cameraService.LockTargetPosition(Vector2.Zero);
        }

        // 锁定位置按钮处理方法
        private void LockPositionToggled(bool isPressed)
        {
            if (isPressed)
                _cameraService.LockTargetPosition(Vector2.Zero);
            else
                _cameraService.UnlockTargetPosition();
        }

        // 锁定旋转按钮处理方法
        private void LockRotationToggled(bool isPressed)
        {
            if (isPressed)
                _cameraService.LockTargetRotation();
            else
                _cameraService.UnlockTargetRotation();
        }

        // 锁定阴影按钮处理方法
        private void LockShadowToggled(bool isPressed)
        {
            if (isPressed)
                _cameraService.LockTargetShadow();
            else
                _cameraService.UnlockTargetShadow();
        }

        // 暂停/恢复游戏
        private void Pause(bool isPressed) => GetTree().Paused = isPressed;

        // 快进/倒退游戏
        private void FastForward() => Engine.TimeScale *= 2.0f;
        private void Rewind() => Engine.TimeScale *= 0.5f;

        // 当位置锁定状态改变时
        private void OnLockPositionStateChanged(bool isPressed)
        {
            _floatBar.LockPositionButton.SetPressedNoSignal(isPressed);
            _lockPositionPrompt.Visible = isPressed;
            _lockPositionInfo.Visible = isPressed;
            if (isPressed)
                _lockPositionUpdateTimer.Start();
            else
                _lockPositionUpdateTimer.Stop();
        }

        // 当旋转锁定状态改变时
        private void OnLockRotationStateChanged(bool isPressed)
        {
            _floatBar.LockRotationButton.SetPressedNoSignal(isPressed);
            _lockRotationPrompt.Visible = isPressed;
            _lockRotationInfo.Visible = isPressed;
            if (isPressed)
                _lockRotationUpdateTimer.Start();
            else
                _lockRotationUpdateTimer.Stop();
        }
        // 当阴影锁定状态改变时
        private void OnLockShadowStateChanged(bool isPressed)
        {
            _floatBar.LockShadowButton.SetPressedNoSignal(isPressed);
            _lockShadowPrompt.Visible = isPressed;
        }
    }
}
