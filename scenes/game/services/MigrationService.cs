using Godot;
using SunriseSunset;
using System;

namespace SunriseSunset
{
	[GlobalClass]
	public partial class MigrationService : Node
	{
		public Func<Vector2> GetLightDirection;
		public Func<float> GetPlanetRotation;

		public float GetTemperatureFactor(Vector2 position)
		{
			float angle = GetLightDirection().AngleTo(position);
			if (angle < float.Pi / 2 && angle > float.Pi / -2)
			{
				return (angle + float.Pi / 2) / float.Pi;
			}
			else
			{
				return 1.0f;
			}
		}
	}
}
