using Godot;
using SunriseSunset;
using System;

namespace SunriseSunset
{
	[GlobalClass]
	public partial class CameraService : Node
	{
        [Signal] public delegate void ZoomChangedEventHandler(Vector2 newZoom);
        [Signal] public delegate void ZoomUpdatedEventHandler();
        [Signal] public delegate void LockPositionChangedEventHandler(bool isLocked);
        [Signal] public delegate void LockRotationChangedEventHandler(bool isLocked);
        [Signal] public delegate void LockShadowChangedEventHandler(bool isLocked);

        [Export] private Camera _camera;

        public Func<Vector2> TargetPositionGetter { get; set; }
        public Func<float> TargetRotationGetter { get; set; }
        public Func<float> TargetShadowRotationGetter { get; set; }

        public override void _Ready()
        {
            // 转发相机缩放值变化信号
            _camera.ZoomChanged += (zoom) =>
            {
                EmitSignal(SignalName.ZoomChanged, zoom);
                EmitSignal(SignalName.ZoomUpdated);
            };

            // 转发相机位置和旋转锁定变化信号
            _camera.LockPositionChanged += (isLocked) =>
                EmitSignal(SignalName.LockPositionChanged, isLocked);
            _camera.LockRotationChanged += (isLocked) =>
                EmitSignal(SignalName.LockRotationChanged, isLocked);
            _camera.LockShadowChanged += (isLocked) =>
                EmitSignal(SignalName.LockShadowChanged, isLocked);
        }

        /// <summary>
        /// 获取当前相机的缩放值
        /// </summary>
        /// <returns>相机缩放值</returns>
        public Vector2 GetCameraZoom() => _camera.Zoom;

        /// <summary>
        /// 锁定相机位置
        /// </summary>
        /// <param name="offset">锁定位置偏移量</param>
        public void LockTargetPosition(Vector2 offset)
        {
            _camera.StartLockPosition(TargetPositionGetter, offset);
        }

        /// <summary>
        /// 解锁相机位置锁定
        /// </summary>
        public void UnlockTargetPosition()
        {
            _camera.StopLockPosition();
        }

        /// <summary>
        /// 锁定相机旋转
        /// </summary>
        public void LockTargetRotation()
        {
            _camera.StartLockRotation(TargetRotationGetter);
        }

        /// <summary>
        /// 解锁相机旋转锁定
        /// </summary>
        public void UnlockTargetRotation()
        {
            _camera.StopLockRotation();
        }

        /// <summary>
        /// 锁定相机阴影（背阳面朝上）
        /// </summary>
        public void LockTargetShadow()
        {
            _camera.StartLockShadow(TargetShadowRotationGetter);
        }

        /// <summary>
        /// 解锁相机阴影锁定
        /// </summary>
        public void UnlockTargetShadow()
        {
            _camera.StopLockShadow();
        }
        
        /// <summary>
        /// 重置相机缩放。
        /// </summary>
        public void ResetCameraZoom()
        {
            _camera.ResetZoom();
        }

        /// <summary>
        /// 设置相机缩放。
        /// </summary>
        /// <param name="value"></param>
        public void SetCameraZoom(Vector2 value)
        {
            _camera.SetZoom(value);
        }
    }
}
