using Godot;
using System;

namespace SunriseSunset
{
    [GlobalClass]
    public partial class LifeStateData : Resource
    {
        [Export] public Texture2D[] Textures;
    }
}