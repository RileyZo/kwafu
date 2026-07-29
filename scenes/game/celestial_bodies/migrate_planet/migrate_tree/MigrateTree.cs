using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class MigrateTree : Node2D
	{
		[Export] public int MaxAge;
		[Export] public float MaxSpeed;
		[Export] public Curve SpeedCurve;
		[Export] public Timer AgeTimer;

		[ExportGroup("Textures")]
		[Export] public Sprite2D Sprite;
		[Export] public Texture2D LightTexture;
		[Export] public Texture2D DarkTexture;

		public int Age
		{
			get => _age;
			set
			{
				if (CurrentState == State.Alive)
				{
					_age = Mathf.Clamp(value, 0, MaxAge);
					GD.Print(value);
					if (value == MaxAge) CurrentState = State.Death; 
				}
			}
		}
		private int _age = 0;

		public enum State { Alive, Death }

		public State CurrentState
		{
			get => _currentState;
			set
			{
				_currentState = value;
				switch (value)
				{
					case State.Alive:
						Sprite.Texture = LightTexture;
						Age = 0;
						AgeTimer.Start();
						break;
					case State.Death:
						Sprite.Texture = DarkTexture;
						AgeTimer.Stop();
						break;
				}
			}
		}
		private State _currentState;

		public void AgeGrowth() => Age++;

		public void Init(float surfaceHeight)
		{
			Sprite.Position = new Vector2(surfaceHeight, 0);
		}

        public override void _Process(double delta)
        {
            if (CurrentState == State.Alive)
			{
				float currentSpeed = MaxSpeed * SpeedCurve.SampleBaked(Age / MaxAge);
				Rotation += currentSpeed * (float)delta;
			}
        }
	}
}
