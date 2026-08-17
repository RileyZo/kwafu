using Godot;
using SunriseSunset;
using System;

namespace SunriseSunset
{
    public partial class Camera : Camera2D
    {
        [Signal] public delegate void PositionChangedEventHandler(Vector2 position);
        [Signal] public delegate void ZoomChangedEventHandler(Vector2 zoom);
        [Signal] public delegate void RotationChangedEventHandler(float rotation);
        [Signal] public delegate void LockPositionChangedEventHandler(bool isLocked);
        [Signal] public delegate void LockRotationChangedEventHandler(bool isLocked);
        [Signal] public delegate void LockShadowChangedEventHandler(bool isLocked);

        // 缩放配置
        [ExportGroup("Zoom Settings")]
        [Export] public Vector2 MaxZoom = Vector2.Zero;
        [Export] public Vector2 MinZoom = Vector2.Zero;
        [Export] public float ZoomFactor = 0.95f;
        [Export] public float ZoomLerpFactor = 10.0f;
        [Export] public float ZoomLerpThreshold = 0.001f;

        // 位置插值配置
        [ExportGroup("Position Lerp Settings")]
        [Export] public float PositionLerpFactor = 5.0f;
        [Export] public float PositionLerpThreshold = 1.0f;

        // 旋转插值配置
        [ExportGroup("Rotation Lerp Settings")]
        [Export] public float RotationLerpFactor = 5.0f;
        [Export] public float RotationLerpThreshold = 0.005f;

        // 内部状态
        private bool _isDragging;
        private Vector2 _dragStartPos = Vector2.Zero;
        private Vector2 _aimZoom = Vector2.One;
        private Vector2 _lockOffset = Vector2.Zero;
        private bool _isLockingPosition;
        private bool _isLockingRotation;
        private bool _isLockingShadow;
        private bool _rotationLockedByShadow;// 标记旋转锁定是否由阴影引起

        // 插值任务节点
        private LerpTaskVector2 _positionLerp;
        private LerpTaskVector2 _zoomLerp;
        private LerpTask _rotationLerp;

        // 锁定值获取器
        private Func<Vector2> _lockPositionGetter { get; set; }
        private Func<float> _lockRotationGetter { get; set; }
        private Func<float> _lockShadowRotationGetter { get; set; }

        // 锁定激活标记（表示已完成初始插值并进入直接同步阶段）
        private bool _positionLockActive;
        private bool _rotationLockActive;

        public override void _EnterTree()
        {
            // 初始化位置插值
            _positionLerp = new LerpTaskVector2
            {
                LerpFactor = PositionLerpFactor,
                GetFrom = () => GlobalPosition,
                SetValue = (value) =>
                    {
                        GlobalPosition = value;
                        EmitSignal(SignalName.PositionChanged, GlobalPosition);
                    },
                Threshold = PositionLerpThreshold
            };
            _positionLerp.TaskCompleted += () => _positionLockActive = true;
            AddChild(_positionLerp);

            // 初始化缩放插值
            _zoomLerp = new LerpTaskVector2
            {
                LerpFactor = ZoomLerpFactor,
                GetFrom = () => Zoom,
                GetTo = () => _aimZoom,
                SetValue = value =>
                    {
                        Zoom = value;
                        EmitSignal(SignalName.ZoomChanged, Zoom);
                    },
                Threshold = ZoomLerpThreshold
            };
            AddChild(_zoomLerp);

            // 初始化旋转插值
            _rotationLerp = new LerpTask
            {
                LerpFactor = RotationLerpFactor,
                GetFrom = () => Rotation,
                SetValue = value =>
                    {
                        Rotation = value;
                        EmitSignal(SignalName.RotationChanged, Rotation);
                    },
                Threshold = 0.005f
            };

            // 锁定模式下，旋转插值完成后进入同步状态
            _rotationLerp.TaskCompleted += () =>
            {
                if (_isLockingRotation) _rotationLockActive = true;
            };

            AddChild(_rotationLerp);
        }


        /// <summary>
        /// 开始拖动。会打断锁定状态。
        /// </summary>
        public void DragStart()
        {
            _isDragging = true;
            if (_isLockingPosition || _isLockingRotation || _isLockingShadow)
            {
                StopLockPosition();
            }
            _dragStartPos = Position;
        }

        /// <summary>
        /// 拖动结束。
        /// </summary>
        public void DragEnd() => _isDragging = false;

        /// <summary>
        /// 拖动移动。根据偏移量改变位置。
        /// </summary>
        /// <param name="offset">偏移量</param>
        public void DragMove(Vector2 offset)
        {
            if (!_isDragging) return;
            Position = _dragStartPos - offset / Zoom.X;
            EmitSignal(SignalName.PositionChanged, GlobalPosition);
        }

        /// <summary>
        /// 根据方向放大或缩小缩放值。
        /// </summary>
        /// <param name="isZoomIn">是否放大</param>
        public void ChangeZoom(bool isZoomIn)
        {
            if (isZoomIn)
            {
                _aimZoom = ClampZoom(_aimZoom /= ZoomFactor);
            }
            else
            {
                _aimZoom = ClampZoom(_aimZoom *= ZoomFactor);
            }

            StartZoomLerp();
        }

        /// <summary>
        /// 设置缩放值。摄像机会通过插值接近设置的缩放值。会被<see cref="MaxZoom"/>和<see cref="MinZoom"/>钳制。
        /// </summary>
        /// <param name="value"></param>
        public new void SetZoom(Vector2 value)
        {
            _aimZoom = ClampZoom(value);
        }

        /// <summary>
        /// 重置缩放。
        /// </summary>
        public void ResetZoom()
        {
            _aimZoom = Vector2.One;
            StartZoomLerp();
        }

        /// <summary>
        /// 开始缩放插值。
        /// </summary>
        private void StartZoomLerp()
        {
            _zoomLerp.Start(ProcessTask.ProcessType.Process);
        }

        /// <summary>
        /// 改变旋转值并发出<see cref="RotationChanged"/>信号。
        /// </summary>
        /// <param name="rotation">新的旋转值</param>
        public void ChangeRotation(float rotation)
        {
            Rotation = rotation;
            EmitSignal(SignalName.RotationChanged, Rotation);
        }

        /// <summary>
        /// 开始锁定位置。
        /// </summary>
        /// <param name="positionGetter">获取锁定目标位置的方法</param>
        /// <param name="offset">锁定偏移量</param>
        public void StartLockPosition(Func<Vector2> positionGetter, Vector2 offset = default)
        {
            _lockPositionGetter = positionGetter;
            _isLockingPosition = true;
            _lockOffset = offset;
            _positionLockActive = false;
            StartPositionLerp(() => _lockPositionGetter() + _lockOffset);
            EmitSignal(SignalName.LockPositionChanged, true);
        }

        /// <summary>
        /// 开始锁定旋转。必须要先锁定位置才能锁定旋转。
        /// </summary>
        /// <param name="rotationGetter">获取锁定目标旋转值的方法</param>
        public void StartLockRotation(Func<float> rotationGetter)
        {
            if (!_isLockingPosition)
            {
                EmitSignal(SignalName.LockRotationChanged, false);
                return;
            }

            _lockRotationGetter = rotationGetter;
            _isLockingRotation = true;
            _rotationLockActive = false;
            _rotationLockedByShadow = false;
            StartRotationLerp(rotationGetter);
            EmitSignal(SignalName.LockRotationChanged, true);
        }

        /// <summary>
        /// 开始锁定阴影。必须先锁定位置。
        /// </summary>
        /// <param name="shadowRotationGetter">获取背阳面角度的方法</param>
        public void StartLockShadow(Func<float> shadowRotationGetter)
        {
            if (!_isLockingPosition)
            {
                EmitSignal(SignalName.LockShadowChanged, false);
                return;
            }

            _lockShadowRotationGetter = shadowRotationGetter;
            _isLockingShadow = true;
            // 锁定阴影时也激活旋转锁定

                _lockRotationGetter = shadowRotationGetter;
                _isLockingShadow = true;
                _rotationLockedByShadow = true;
                if (!_isLockingRotation)
                {
                    _isLockingRotation = true;
                }
                _rotationLockActive = false;
                StartLockRotation(shadowRotationGetter);
                EmitSignal(SignalName.LockRotationChanged, true);
                EmitSignal(SignalName.LockShadowChanged, true);
        }
        
        /// <summary>
        /// 停止锁定旋转并将旋转值重置。
        /// </summary>
        public void StopLockRotation()
        {
            _rotationLerp.Stop();
            _isLockingRotation = false;
            _rotationLockActive = false;
            _rotationLockedByShadow = false;

            if (_isLockingShadow)
            {
                StopLockShadow();
            }
            if (Rotation != 0) StartRotationLerp(() => 0.0f);
            EmitSignal(SignalName.LockRotationChanged, false);
        }

        /// <summary>
        /// 停止锁定位置和旋转。
        /// </summary>
        public void StopLockPosition()
        {
            _positionLerp.Stop();
            _isLockingPosition = false;
            _positionLockActive = false;
            StopLockShadow();
            StopLockRotation();
            EmitSignal(SignalName.LockPositionChanged, false);
        }

        /// <summary>
        /// 停止锁定阴影。
        /// </summary>
        public void StopLockShadow()
        {
            _isLockingShadow = false;
            EmitSignal(SignalName.LockShadowChanged, false);
            if (_rotationLockedByShadow)
            {
                _rotationLockedByShadow = false;

                if (_isLockingRotation && _lockPositionGetter != null)
                {
                    _rotationLockActive = false;
                    StartRotationLerp(_lockRotationGetter);
                    EmitSignal(SignalName.LockRotationChanged, true);
                }
            }
        }

        // 激活锁定时直接同步位置或旋转。
        public override void _Process(double delta)
        {
            if (_positionLockActive && _lockPositionGetter != null)
            {
                GlobalPosition = _lockPositionGetter() + _lockOffset;
                EmitSignal(SignalName.PositionChanged, GlobalPosition);
            }

            if (_rotationLockActive && _lockRotationGetter != null)
            {
                Rotation = _lockRotationGetter();
                EmitSignal(SignalName.RotationChanged, Rotation);
            }
        }

        /// <summary>
        /// 开始位置插值。
        /// </summary>
        /// <param name="toGetter"> 目标位置获取方法</param>
        private void StartPositionLerp(Func<Vector2> toGetter)
        {
            _positionLerp.GetTo = () => toGetter();
            _positionLerp.Start(ProcessTask.ProcessType.Process);
        }

        /// <summary>
        /// 开始旋转插值。
        /// </summary>
        /// <param name="toGetter">目标旋转获取方法</param>
        private void StartRotationLerp(Func<float> toGetter)
        {
            _rotationLerp.GetTo = () => toGetter();
            _rotationLerp.Start(ProcessTask.ProcessType.Process);
        }
        
        /// <summary>
        /// 根据<see cref="MaxZoom"/>和<see cref="MinZoom"/>钳制缩放值。
        /// </summary>
        /// <param name="value">缩放值</param>
        /// <returns>钳制之后的值</returns>
        private Vector2 ClampZoom(Vector2 value)
        {
            if (MaxZoom != Vector2.Zero)
                value = new Vector2(Mathf.Min(MaxZoom.X, value.X), Mathf.Min(MaxZoom.Y, value.Y));
            if (MinZoom != Vector2.Zero)
                value = new Vector2(Mathf.Max(MinZoom.X, value.X), Mathf.Max(MinZoom.Y, value.Y));
            return value;
        }
    }
}