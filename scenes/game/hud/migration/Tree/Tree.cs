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

		public int RegionId { get; private set; } = -1;

		public enum State
		{
			Infant,
			Adult,
			Elder,
			Dead,
		}

		public override void _Ready()
		{
			SetProcess(false);
			SetRandomState();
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

		public void BindRegion(MigrationRegion region)
		{
			_region = region;
			RegionId = region.Id;
			RecalculateSpeed();
			SetProcess(true);
		}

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

		private void SetRandomState()
		{
			var states = Enum.GetValues<State>();
			var randomState = states[(int)(GD.Randi() % states.Length)];
			SetState(randomState);
		}

		public void SetState(State state)
		{
			var texture = StateToTextureMap[state];
			TreeButton.Icon = texture;
			TreeButton.Position = new Vector2(-TreeButton.Size.X, -TreeButton.Size.Y * 0.5f);
		}

		public void SetSpeed(float speed)
		{
			_moveSpeed = speed;
		}

		private void OnTreeButtonPressed()
		{
			EmitSignal(SignalName.Selected, _region);
		}
	}
}