using Godot;
using System;

namespace SunriseSunset
{
    public partial class MigrateTree : Node2D
    {
        [Export] public float MaxSpeed;
        [Export] public Sprite2D Sprite;
        [Export] public Godot.Collections.Dictionary<LifeState, LifeStateData> LifeStateDatas = [];

        /// <summary>
        /// 迁徙树的生命状态。迁徙树会通过<see cref="LifeStateDatas"/>来获取不同状态下的配置数据。
        /// </summary>
        public enum LifeState
        {
            Infant,
            Adult,
            Elder,
            Dead,
        }

        private LifeState _state;
        private LifeStateData _stateData;
        private bool _isAlive;
        private int _age;
        private float _speed;
        private int _lastStateAge;

        // 当前状态
        public LifeState State
        {
            get => _state;
            set
            {
                if (_state == value) return;

                _state = value;
                _stateData = LifeStateDatas[value];
                _lastStateAge = _age; // 记录进入新状态时的年龄
                OnStateChanged(value);
                UpdateSpeed();
            }
        }

        // 是否存活
        public bool IsAlive
        {
            get => _isAlive;
            set
            {
                if (_isAlive != value)
                {
                    _isAlive = value;
                    if (_isAlive) ResetState();
                    else State = LifeState.Dead; 
                }
            }
        }

        // 当前年龄。每次年龄增加时，会检查是否需要切换到下一个状态。
        public int Age
        {
            get => _age;
            set
            {
                _age = value;
                if (_age > _stateData.MaxAge && _state < LifeState.Dead)
                    State++;
                UpdateSpeed();
            }
        }

        // 当前迁徙速度。
        public float Speed => _speed;

        // 当前经度。经度是指迁徙树在行星表面的位置角度，范围为0到2π。
        public float Longitude
        {
            get => Rotation;
            set => Rotation = value % (Mathf.Pi * 2);
        }

        // 初始时重置状态
        public override void _Ready()
        {
            ResetState();
        }

        /// <summary>
        /// 重置所有状态到初始值
        /// </summary>
        public void ResetState()
        {
            _isAlive = true;
            _age = 0;
            _speed = 0;
            _lastStateAge = 0;
            _stateData = LifeStateDatas[LifeState.Infant];
            State = LifeState.Infant;
        }

        /// <summary>
        /// 增加迁徙树的年龄。每次调用该方法，年龄会增加1，并检查是否需要切换到下一个状态。
        /// </summary>
        public void Grow() => Age++;

        /// <summary>
        /// 当状态改变时，更新精灵的纹理。
        /// </summary>
        /// <param name="state">新状态</param>
        private void OnStateChanged(LifeState state)
        {
            Sprite.Texture = _stateData.Texture;
        }

        /// <summary>
        /// 根据状态数据更新当前迁徙速度。
        /// </summary>
        private void UpdateSpeed()
        {
            if (_lastStateAge >= _stateData.MaxAge)
            {
                _speed = 0;
                return;
            }

            // 计算在状态内的进度
            float progress = (float)(_age - _lastStateAge) / (_stateData.MaxAge - _lastStateAge);

            // 使用曲线采样计算速度系数
            float speedFactor = _stateData.SpeedCurve.SampleBaked(progress);
            _speed = MaxSpeed * speedFactor;
        }

        /// <summary>
        /// 应用地表高度。
        /// </summary>
        /// <param name="surfaceHeight"></param>
        public void ApplySurfaceHeight(float surfaceHeight)
        {
            Sprite.Position = new Vector2(surfaceHeight, 0);
        }

        public override void _Process(double delta)
        {
            // 如果存活且速度大于0
            if (_isAlive && _speed > 0)
            {
                // 根据迁徙速度更新经度
                Longitude += _speed * (float)delta;
            }
        }
    }
}