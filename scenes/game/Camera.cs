using Godot;
using SunriseSunset;

namespace SunriseSunset
{
    public partial class Camera : Camera2D
    {
        /// <summary>
        /// 通过<see cref="DragStart"/>改变位置时发出。
        /// </summary>
        /// <param name="position">变化后的全局位置</param>
        [Signal] public delegate void PositionChangedEventHandler(Vector2 position);

        /// <summary>
        /// 通过<see cref="ChangeZoom(bool)"/>改变缩放后，在达到线性插值死去前每次对缩放值进行插值过渡都会发出。
        /// </summary>
        /// <param name="zoom">插值后的缩放值</param>
        [Signal] public delegate void ZoomChangedEventHandler(Vector2 zoom);

        /// <summary>
        /// 通过<see cref="ChangeRotation(float)"/>改变旋转时发出。
        /// </summary>
        /// <param name="rotation">改变后的旋转值</param>
        [Signal] public delegate void RotationChangedEventHandler(float rotation);

        /// <summary>
        /// 最大缩放值。
        /// </summary>
        [Export] public Vector2 MaxZoom = Vector2.Zero;

        /// <summary>
        /// 最小缩放值。
        /// </summary>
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

        /// <summary>
        /// 让摄像头进入拖动状态。
        /// </summary>
        public void DragStart()
        {
            _isDragging = true;
            _startPosition = Position;
        }

        /// <summary>
        /// 让摄像头脱离拖动状态。
        /// </summary>
        public void DragEnd()
        {
            _isDragging = false;
        }

        /// <summary>
        /// 根据拖动偏移移动摄像头。只有在调用此方法之前调用了<see cref="DragStart"/>方法且没有调用<see cref="DragEnd"/>方法，摄像头的位置才会移动。
        /// </summary>
        /// <param name="offset">拖动的偏移量</param>
        public void DragMove(Vector2 offset)
        {
            if (_isDragging)
            {
                Position = _startPosition - offset / Zoom.X;
                EmitSignal(SignalName.PositionChanged, GlobalPosition);
            }
        }

        /// <summary>
        /// 更改摄像头缩放。缩放大小受到<see cref="MinZoom"/>和<see cref="MaxZoom"/>的限制。
        /// </summary>
        /// <param name="isZoomIn">是否放大</param>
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

            EmitSignal(SignalName.ZoomChanged, Zoom);
        }

        /// <summary>
        /// 更改摄像头旋转值并触发<see cref="RotationChanged">信号。
        /// </summary>
        /// <param name="rotation"></param>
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
            }
        }
    }
}