using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	[GlobalClass]
	public partial class LifeStateData : Resource
	{
		[Export] public Texture2D Texture;
		[Export] public int MaxAge;
		[Export] public float MaxSpeed;
		[Export] public Curve SpeedCurve;
	}
}