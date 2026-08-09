using Godot;
using SunriseSunset;

namespace SunriseSunset
{
    public partial class StarMapFloatBar : Control
    {
        [Signal] public delegate void LockPositionStateChangedEventHandler(bool isLocked);
        [Signal] public delegate void LockRotationStateChangedEventHandler(bool isLocked);

        [Export] public Control StarMapControl;

        private CameraService _cameraService;

        public override void _Ready()
        {
            // 获取摄像机服务
            _cameraService = ServiceFinder.FindService<CameraService>(this);

            // 监听摄像机服务状态变化，转发为自身信号
            _cameraService.LockPositionChanged += (isLock) =>
                EmitSignal(SignalName.LockPositionStateChanged, isLock);

            _cameraService.LockRotationChanged += (isLock) =>
                EmitSignal(SignalName.LockRotationStateChanged, isLock);

            // 与星图节点共享可见性
            StarMapControl.VisibilityChanged += () =>
            {
                Visible = StarMapControl.IsVisibleInTree();
            };
        }

        // 锁定位置按钮处理方法
        public void LockPositionToggled(bool isPressed)
        {
            if (isPressed)
                _cameraService.LockTargetPosition(Vector2.Zero);
            else
                _cameraService.UnlockTargetPosition();
        }

        // 锁定旋转按钮处理方法
        public void LockRotationToggled(bool isPressed)
        {
            if (isPressed)
                _cameraService.LockTargetRotation();
            else
                _cameraService.UnlockTargetRotation();
        }

        // 暂停/恢复游戏
        public void Pause(bool isPressed) => GetTree().Paused = isPressed;

        // 快进/倒退游戏
        public void FastForward() => Engine.TimeScale *= 2.0f;
        public void Rewind() => Engine.TimeScale *= 0.5f;
    }
}
