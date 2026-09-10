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
        public float _IsAngle;
        private float _speed;
        private float _dotProduct;
        private int _lastStateAge;
        private static readonly Random _random = new Random();

        // 当前状态
        public LifeState State
        {
            get => _state;
            set
            {
                if (_state == value) return;

                _state = value;
                _stateData = LifeStateDatas[value];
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

        public float IsAngle
        {
            get => _IsAngle;
            set
            {
                _IsAngle = value;
                float angleDeg = _IsAngle * 180f / MathF.PI;
                if (angleDeg < 0)
                {
                    angleDeg = 360f + angleDeg;
                }
                UpdateStateByAngle(angleDeg);
            }
        }

        private void UpdateStateByAngle(float angleDeg)
        {
            if (!_isAlive) return;
            
            LifeState targetState;
            
            if (angleDeg >= 0 && angleDeg < 60)
            {
                targetState = LifeState.Adult;
            }
            else if (angleDeg >= 60 && angleDeg < 90)
            {
                targetState = LifeState.Elder;
            }
            else if (angleDeg >= 90 && angleDeg < 270)
            {
                // 背光面，树死亡
                IsAlive = false;
                return;
            }
            else if (angleDeg >= 270 && angleDeg < 300)
            {
                targetState = LifeState.Infant;
            }
            else // 300 ~ 360度
            {
                targetState = LifeState.Adult;
            }
            
            // 只在状态变化时更新
            if (State != targetState)
            {
                State = targetState;
            }
        }

        // 当前迁徙速度。
        public float Speed => _speed;

        // 当前经度。经度是指迁徙树在行星表面的位置角度，范围为0到2π。
        public float Longitude
        {
            get
            {
                float rot = Rotation % (float)(Math.PI * 2);
                if (rot < 0) rot += (float)(Math.PI * 2);
                return rot;
            }
            set => Rotation = value;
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
            _speed = 0;
            _lastStateAge = 0;
            _stateData = LifeStateDatas[LifeState.Infant];
            State = LifeState.Infant;
        }

        /// <summary>
        /// 当状态改变时，更新精灵的纹理。
        /// </summary>
        /// <param name="state">新状态</param>
        private void OnStateChanged(LifeState state)
        {
            Sprite.Texture = _stateData.Textures[_random.Next(_stateData.Textures.Length)];
        }
        public float DotProduct
        {
            get => _dotProduct;
            set
            {
                _dotProduct = value;
                UpdateSpeed();
            }
        }

        /// <summary>更新当前迁徙速度。
        /// </summary>
        private void UpdateSpeed()
        {
            // 点积 > 0 时，速度为 MaxSpeed × 点积
            // 点积 <= 0 时，速度为 0
            if (_dotProduct > 0)
            {
                _speed = MaxSpeed * _dotProduct;
            }
            else
            {
                _speed = 0;
                
            }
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