// Tree.cs - 修改运动逻辑

using Godot;
using System;

namespace SunriseSunset
{
    public partial class Tree : Node2D
    {
        [Signal] public delegate void SelectedEventHandler(MigrationRegion region);
        [Signal] public delegate void TreeReachedLeftBoundaryEventHandler(Tree tree);
        [Export] private Button TreeButton;
        [Export] private Godot.Collections.Dictionary<State, Texture2D> StateToTextureMap = [];
        private float _moveSpeed = 10f;
        private float _minX;
        private float _maxX;
        private MigrationRegion _region;
        private float _totalDistance;
        private bool _isActive = true;
        /// <summary>
        /// 获取树木绑定的区域ID。
        /// </summary>
        public int RegionId { get; private set; } = -1;

        /// <summary>
        /// 树木的生命周期状态。
        /// </summary>
        public enum State
        {
            Infant,
            Adult,
            Elder,
            Dead
        }

        /// <summary>
        /// 节点准备就绪时调用，初始化按钮位置并暂停处理。
        /// </summary>
        public override void _Ready()
        {
            SetProcess(false);
            TreeButton.Position = new Vector2(-TreeButton.Size.X, -TreeButton.Size.Y * 0.5f);
        }

        /// <summary>
        /// 每帧调用，更新树木位置并在超出左边界时销毁。
        /// </summary>
        /// <param name="delta">帧间隔时间（秒）</param>
        public override void _Process(double delta)
        {
            if (!_isActive)
            {
                return;
            }
            Position += Vector2.Left * _moveSpeed * (float)delta;
        
            if (Position.X <= _minX)
            {
                _isActive = false;
                EmitSignal(SignalName.TreeReachedLeftBoundary, this);
                QueueFree();
                return;
            }
            UpdateStateByPosition();
        }

        /// <summary>
        /// 获取树木当前移动速度。
        /// </summary>
        /// <returns>移动速度（像素/秒）</returns>
        public float GetSpeed()
        {
            return _moveSpeed;
        }

        /// <summary>
        /// 将树木绑定到指定区域，并开始移动。
        /// </summary>
        /// <param name="region">绑定的区域实例</param>
        public void BindRegion(MigrationRegion region)
        {
            _region = region;
            RegionId = region.Id;
            RecalculateSpeed();
            _isActive = true;
            SetProcess(true);
        }

        /// <summary>
        /// 获取树木绑定的区域。
        /// </summary>
        /// <returns>绑定的区域实例</returns>
        public MigrationRegion GetRegion()
        {
            return _region;
        }

        /// <summary>
        /// 设置树木的移动边界。
        /// </summary>
        /// <param name="minX">最小X坐标</param>
        /// <param name="maxX">最大X坐标</param>
        /// <param name="resetPosition">是否重置位置到右边界</param>
        public void SetBounds(float minX, float maxX, bool resetPosition = false)
        {
            _minX = Mathf.Min(minX, maxX);
            _maxX = Mathf.Max(minX, maxX);
            _totalDistance = _maxX - _minX;
            if (resetPosition)
            {
                Position = new Vector2(_maxX, Position.Y);
            }
            RecalculateSpeed();
        }

        /// <summary>
        /// 根据区域存活时间和移动距离重新计算移动速度。
        /// </summary>
        private void RecalculateSpeed()
        {
            float distance = _maxX - _minX;
            float lifetimeSeconds = _region.MaxAliveTime;
            _moveSpeed = distance / lifetimeSeconds;
        }

        /// <summary>
        /// 根据当前位置更新树木状态。
        /// </summary>
        private void UpdateStateByPosition()
        {
            // 计算从右边界开始的进度 (0 到 1)
            float progress = (_maxX - Position.X) / _totalDistance;
            State newState;
            if (progress < 0.25f) 
            {
                newState = State.Infant;
            }
            else if (progress < 0.5f)    
            {
                newState = State.Adult;
            }
            else if (progress < 0.75f)   
            {
                newState = State.Elder;
            }
            else                        
            {
                newState = State.Dead;
            }
            SetState(newState);
        }

        /// <summary>
        /// 设置树木状态并更新对应的纹理。
        /// </summary>
        /// <param name="state">目标状态</param>
        public void SetState(State state)
        {
            if (!StateToTextureMap.ContainsKey(state))
            {
                return;
            }
            Texture2D texture = StateToTextureMap[state];
            TreeButton.Icon = texture;
            TreeButton.Position = new Vector2(-TreeButton.Size.X, -TreeButton.Size.Y * 0.5f);
        }

        /// <summary>
        /// 手动设置树木移动速度。
        /// </summary>
        /// <param name="speed">移动速度（像素/秒），不能小于0</param>
        public void SetSpeed(float speed)
        {
            _moveSpeed = Mathf.Max(0f, speed);
        }

        /// <summary>
        /// 树木按钮被按下时触发 Selected 信号。
        /// </summary>
        private void OnTreeButtonPressed()
        {
            EmitSignal(SignalName.Selected, _region);
        }
    }
}