using Godot;
using SunriseSunset;

namespace SunriseSunset
{
    public partial class Camera : Camera2D
    {
        [Signal] public delegate void PositionChangedEventHandler(Vector2 position);
        [Signal] public delegate void ZoomChangedEventHandler(Vector2 zoom);
        [Signal] public delegate void RotationChangedEventHandler(float rotation);
        
        
        [Signal] public delegate void LockStartedEventHandler();//开始锁定
        [Signal] public delegate void LockEndedEventHandler();//结束

        [Export] public Vector2 MaxZoom = Vector2.Zero;
        [Export] public Vector2 MinZoom = Vector2.Zero;

        /// <summary>
        /// 缩放倍率。缩放时，缩放值将乘以或除以这个倍率。
        /// </summary>
        [Export] public float ZoomFactor = 0.95f;

        /// <summary>
        /// 缩放平滑过渡的线性插值死区，缩放差值低于这个值时将停止插值。
        /// </summary>
        [Export] public float ZoomLerpDeathZone = 0.001f;

        /// <summary>
        /// 缩放平滑过渡的线性插值倍率。值越高，插值速度越快。
        /// </summary>
        [Export] public float ZoomLerpFactor = 10.0f;

        /// <summary>
        /// 旋转平滑过渡的速度。值越高，旋转跟随/回正速度越快。
        /// </summary>
        [Export] public float RotationSmoothSpeed = 0.15f;

        // 是否处于拖动状态
        private bool _isDragging = false;

        // 摄像头开始拖动时的位置
        private Vector2 _startPosition = Vector2.Zero;

        // 目标缩放倍率
        private Vector2 _aimZoom = Vector2.One;

        // 当前行星的旋转角度
        private float _currentPlanetRotation = 0.0f;
        
        // 是否正在回正旋转
        private bool _isResettingRotation = false;

        private Vector2 _lockTargetPosition = Vector2.Zero;//锁定目标位置
        private Vector2 _lockOffset = Vector2.Zero;//锁定位置偏移量
        private bool _isLockingPosition = false;//是否锁定位置
        private bool _isLockingRotation = false;//是否锁定旋转

        public void DragStart()
        {
             _isDragging = true;//拖拽标志
            if (_isLockingPosition || _isLockingRotation)
            {
                EndLock();
            }
            _startPosition = Position;
        }

        public void DragEnd()
        {
            _isDragging = false;
        }

        public void DragMove(Vector2 offset)
        {
            if (_isDragging)
            {
                Position = _startPosition - offset / Zoom.X;
                EmitSignal(SignalName.PositionChanged, GlobalPosition);
            }
        }

        public void ChangeZoom(bool isZoomIn)
        {
            if (isZoomIn)
            {
                _aimZoom /= ZoomFactor;
                if (MaxZoom != Vector2.Zero)
                {
                    _aimZoom = new Vector2(
                        Mathf.Min(MaxZoom.X, _aimZoom.X),
                        Mathf.Min(MaxZoom.Y, _aimZoom.Y)
                    );
                }
            }
            else
            {
                _aimZoom *= ZoomFactor;
                if (MinZoom != Vector2.Zero)
                {
                    _aimZoom = new Vector2(
                        Mathf.Max(MinZoom.X, _aimZoom.X),
                        Mathf.Max(MinZoom.Y, _aimZoom.Y)
                    );
                }
            }
        }

        /// <summary>
        /// 改变摄像机的旋转并发出<see cref="RotationChanged"/>信号。直接修改摄像机的旋转值或调用Rotate()、LookAt()方法不会发出该信号。
        /// </summary>
        /// <param name="rotation">旋转值</param>
        public void ChangeRotation(float rotation)
        {
            Rotation = rotation;
            EmitSignal(SignalName.RotationChanged, Rotation);
        }

        //获取行星位置
        public void OnCelestialBodyPositionUpdated(Vector2 planetPosition)
        {
            if (_isLockingPosition)
            {
                _lockTargetPosition = planetPosition;
                EmitSignal(SignalName.PositionChanged, GlobalPosition);
            }
        }

        //获取行星旋转
        public void OnCelestialBodyRotationUpdated(float planetRotation)
        {
            // 始终更新行星的当前旋转角度
            _currentPlanetRotation = planetRotation;
        }

        //开始锁定位置
        public void StartLockPosition(Vector2 offset = default)
        {
            
                _isLockingPosition = true;
                _lockOffset = offset;
                EmitSignal(SignalName.LockStarted);
            
        }

        //开始锁定旋转
        public void StartLockRotation()
        {
                _isResettingRotation = false;
                EmitSignal(SignalName.LockStarted);
            
        }

        //结束锁定
        public void EndLock()
        {
                _isLockingPosition = false;
                _isLockingRotation = false;
                _isResettingRotation = true;
                _lockOffset = Vector2.Zero;
                EmitSignal(SignalName.LockEnded);
            
        }


    public void OnTargetStateUpdated(Vector2 position, float rotation, bool isPositionLocked, bool isRotationLocked)
    {
        if(_isDragging) return;//拖拽时不锁定位置和旋转
        _isLockingPosition = isPositionLocked;
        _isLockingRotation = isRotationLocked;
        
        if (position != Vector2.Zero)
        {
            if (_isLockingPosition)
            {
                StartLockPosition(Vector2.Zero);
                OnCelestialBodyPositionUpdated(position);
            }
        }       
        if (_isLockingRotation)//按下锁定旋转，也会锁定位置
        {
            StartLockPosition(Vector2.Zero);
            OnCelestialBodyPositionUpdated(position);
            StartLockRotation();
            OnCelestialBodyRotationUpdated(rotation);
        }
    }

        public void OnRestScaleButtonPressed() => _aimZoom = Vector2.One;

        // 摄像头将在每一帧对缩放变化进行线性插值
        public override void _Process(double delta)
        {
            float deltaFloat = (float)delta;
            
            // 只有差值大于死区时才会进行插值
            if ((Zoom - _aimZoom).Length() > ZoomLerpDeathZone)
            {
                Zoom = Zoom.Lerp(_aimZoom, deltaFloat * ZoomLerpFactor);
                EmitSignal(SignalName.ZoomChanged, Zoom);
            }

            // 移动到锁定目标位置
            if (_isLockingPosition)
            {
                Vector2 targetPosition = _lockTargetPosition + _lockOffset;
                
                GlobalPosition = GlobalPosition.Lerp(targetPosition, deltaFloat * 2.0f);
                
                //如果接近，直接跳
                if (GlobalPosition.DistanceTo(targetPosition) < 0.1f)
                {
                    GlobalPosition = targetPosition;
                }
                
                EmitSignal(SignalName.PositionChanged, GlobalPosition);
            }

            // 处理旋转跟随或回正
            if (_isLockingRotation)
            {
                // 计算当前旋转到目标旋转的角度差
                float angleDifference = Mathf.AngleDifference(Rotation, _currentPlanetRotation);
                
                // 如果角度差很小，直接设置为目标旋转
                if (Mathf.Abs(angleDifference) < 0.005f)
                {
                    Rotation = _currentPlanetRotation;
                }
                else
                {
                    // 线性插值：每帧移动一定比例的角度差
                    Rotation += angleDifference * deltaFloat * RotationSmoothSpeed;
                }
                
                EmitSignal(SignalName.RotationChanged, Rotation);
            }
            else if (_isResettingRotation)
            {
                // 计算当前旋转到0度的角度差
                float angleDifference = Mathf.AngleDifference(Rotation, 0.0f);
                
                // 如果角度差很小，直接设置为0并停止回正
                if (Mathf.Abs(angleDifference) < 0.005f)
                {
                    Rotation = 0.0f;
                    _isResettingRotation = false;
                }
                else
                {
                    // 线性插值：每帧移动一定比例的角度差
                    Rotation += angleDifference * deltaFloat * RotationSmoothSpeed;
                }
                
                EmitSignal(SignalName.RotationChanged, Rotation);
            }
            else if (!_isLockingRotation)
            {
                _isResettingRotation = true;
            }
        }
    }
}