using Godot;
using System;

namespace SunriseSunset
{
    public partial class MigrateTree : Node2D
    {
        [Export] public Sprite2D Sprite;
        [Export] public Godot.Collections.Dictionary<LifeState, LifeStateData> LifeStateDatas = [];

        public enum LifeState
        {
            Infant,
            Adult,
            Elder,
            Dead
        }

        private LifeState _state;
        private LifeStateData _stateData;
        private int _age;
        private float _speed;
        private int _lastStateAge;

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

        public int Age
        {
            get => _age;
            set
            {
                _age = value;
                if (_age >= _stateData.MaxAge &&_state < LifeState.Dead)
                    State++;
                UpdateSpeed();
            }
        }

        public float Speed => _speed;

        public float Longitude
        {
            get => Rotation;
            set => Rotation = value;
        }

        public void Grow() => Age++;

        public void Die() => State = LifeState.Dead;

        public override void _Ready()
        {
            ResetState();
        }

        /// <summary>
        /// 重置所有状态到初始值
        /// </summary>
        public void ResetState()
        {
            _age = 0;
            _speed = 0;
            _lastStateAge = 0;
            _stateData = LifeStateDatas[LifeState.Infant];
            State = LifeState.Infant;
        }

        // 当状态改变时，更新精灵的纹理
        private void OnStateChanged(LifeState state)
        {
            Sprite.Texture = _stateData.Texture;
        }

        // 计算当前速度
        private void UpdateSpeed()
        {
            if (_lastStateAge >= _stateData.MaxAge)
            {
                _speed = 0;
                return;
            }

            // 计算在状态内的进度 (0-1)
            float progress = (float)(_age - _lastStateAge) / (_stateData.MaxAge - _lastStateAge);

            // 使用曲线采样计算速度系数
            float speedFactor = _stateData.SpeedCurve.SampleBaked(progress);
            _speed = _stateData.MaxSpeed * speedFactor;
        }

        // 应用地表高度
        public void ApplySurfaceHeight(float surfaceHeight)
        {
            Sprite.Position = new Vector2(surfaceHeight, 0);
        }

        public override void _Process(double delta)
        {
            // 如果存活且速度大于0
            if (_state != LifeState.Dead && _speed > 0)
            {
                Longitude += _speed * (float)delta;
            }
        }
    }
}