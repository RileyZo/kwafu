using Godot;
using SunriseSunset;

namespace SunriseSunset
{
    [GlobalClass]
    public partial class PlanetOrbit : Resource
    {
        [Export] public PackedScene PlanetScene;
        [Export] public float Radius;
        [Export] public float Speed;
        [Export] public float Width;
        [Export] public Color Color;
    }
}
