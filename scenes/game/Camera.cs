using Godot;
using SunriseSunset;

namespace SunriseSunset
{
    public partial class Camera : Camera2D
    {
        [Signal] public delegate void PositionChangedEventHandler(Vector2 position);
        [Signal] public delegate void ZoomChangedEventHandler(Vector2 zoom);
        [Signal] public delegate void RotationChangedEventHandler(float rotation);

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

        // 是否处于拖动状态
        private bool _isDragging = false;

        // 摄像头开始拖动时的位置
        private Vector2 _startPosition = Vector2.Zero;

        // 目标缩放倍率
        private Vector2 _aimZoom = Vector2.One;

        public void DragStart()
        {
            _isDragging = true;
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

        // 摄像头将在每一帧对缩放变化进行线性插值
        public override void _Process(double delta)
        {
            // 只有差值大于死区时才会进行插值
            if ((Zoom - _aimZoom).Length() > ZoomLerpDeathZone)
            {
                Zoom = Zoom.Lerp(_aimZoom, (float)delta * ZoomLerpFactor);
                EmitSignal(SignalName.ZoomChanged, Zoom);
            }
        }
    }
}