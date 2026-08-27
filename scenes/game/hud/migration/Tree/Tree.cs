using Godot;
using System;

namespace SunriseSunset
{
    public partial class Tree : Node2D
    {
        [Signal] public delegate void SelectedEventHandler(MigrationRegion region);

        [Export] private Button TreeButton;

        [Export]
        private Godot.Collections.Dictionary<State, Texture2D> StateToTextureMap = [];

        private float _moveSpeed = 10f;
        private float _minX;
        private float _maxX;
        private MigrationRegion _region;

        /// <summary>
        /// 获取树木绑定的区域ID。
        /// </summary>
        public int RegionId { get; private set; } = -1;

        /// <summary>
        /// 树木的生命周期状态。
        /// </summary>
        public enum State
        {
            /// <summary>幼苗期</summary>
            Infant,
            /// <summary>成长期</summary>
            Adult,
            /// <summary>老年期</summary>
            Elder,
            /// <summary>死亡</summary>
            Dead,
        }

        public override void _Ready()
        {
            SetProcess(false);
            //SetRandomState();
            TreeButton.Position = new Vector2(-TreeButton.Size.X, -TreeButton.Size.Y * 0.5f);
        }

        public override void _Process(double delta)
        {
            Position += Vector2.Left * _moveSpeed * (float)delta;
            if (Position.X <= _minX)
            {
                Position = new Vector2(_maxX, Position.Y);
                SetRandomState();
                TreeButton.Position = new Vector2(-TreeButton.Size.X, -TreeButton.Size.Y * 0.5f);
            }
        }

        /// <summary>
        /// 将树木绑定到指定区域。
        /// </summary>
        /// <param name="region">要绑定的区域实例</param>
        public void BindRegion(MigrationRegion region)
        {
            _region = region;
            RegionId = region.Id;
            RecalculateSpeed();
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
        /// <param name="minX">左边界</param>
        /// <param name="maxX">右边界</param>
        /// <param name="resetPosition">是否将树木位置重置到右边界</param>
        public void SetBounds(float minX, float maxX, bool resetPosition = false)
        {
            _minX = Mathf.Min(minX, maxX);
            _maxX = Mathf.Max(minX, maxX);
            if (resetPosition)
            {
                Position = new Vector2(_maxX, Position.Y);
            }
            RecalculateSpeed();
        }

        /// <summary>
        /// 根据区域存活时间重新计算树木的移动速度。
        /// </summary>
        private void RecalculateSpeed()
        {
            if (_region == null)
            {
                return;
            }
            float distance = _maxX - _minX;
            float lifetimeSeconds = _region.MaxAliveTime;
            _moveSpeed = distance / lifetimeSeconds;
        }

        /// <summary>
        /// 随机设置树木的状态。
        /// </summary>
        private void SetRandomState()
        {
            var states = Enum.GetValues<State>();
            var randomState = states[(int)(GD.Randi() % states.Length)];
            SetState(randomState);
        }

        /// <summary>
        /// 设置树木的状态并更新对应的纹理。
        /// </summary>
        /// <param name="state">目标状态</param>
        public void SetState(State state)
        {
            var texture = StateToTextureMap[state];
            TreeButton.Icon = texture;
            TreeButton.Position = new Vector2(-TreeButton.Size.X, -TreeButton.Size.Y * 0.5f);
        }

        /// <summary>
        /// 手动设置树木的移动速度。
        /// </summary>
        /// <param name="speed">移动速度（像素/秒）</param>
        public void SetSpeed(float speed)
        {
            _moveSpeed = speed;
        }

        /// <summary>
        /// 树木按钮被按下时触发，发出选中信号。
        /// </summary>
        private void OnTreeButtonPressed()
        {
            EmitSignal(SignalName.Selected, _region);
        }
    }
}