using Godot;
using System;

namespace SunriseSunset
{
    public partial class MigrateTree : Node2D
    {
        [Export] public Sprite2D Sprite { get; private set; }
        [Export] public int MaxAge { get; private set; }
        [Export] public Godot.Collections.Dictionary<int, Texture2D> AgeToTextureMap = [];

        [ExportGroup("Speed Change Fator")]
        [Export] public Curve SpeedCurve { get; private set; }
        [Export] public float MaxSpeed { get; private set; }

        private static MigrationService _migrationService;

        public int Age
        {
            get => _age;
            private set
            {
                _age = Mathf.Min(value, MaxAge);
                UpdateTextureForAge();
            }
        }

        public float Longitude
        {
            get => Rotation % (float.Pi * 2);
            set => Rotation = value;
        }

        private int _age = 0;
        private float _speed = 0;

        public override void _EnterTree()
        {
            if (_migrationService == null)
                _migrationService = ServiceFinder.FindService<MigrationService>(this);

            SpeedCurve.BakeResolution = MaxAge;
        }

        public void Grow() => Age++;

        public void ApplySurfaceHeight(float height)
        {
            Sprite.Position = new Vector2(height, 0);
        }

        public override void _PhysicsProcess(double delta)
        {
            _speed = SpeedCurve.SampleBaked(Age / MaxAge) * MaxSpeed;
            Longitude += _speed * (float)delta;
        }

        private void UpdateTextureForAge()
        {
            if (AgeToTextureMap.ContainsKey(Age))
            {
                Sprite.Texture = AgeToTextureMap[Age];
            }
        }
    }
}