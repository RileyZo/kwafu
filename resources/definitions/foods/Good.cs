using Godot;
using System;

namespace SunriseSunset.Definitions
{
    [GlobalClass]
    public partial class Good : Resource
    {
        [Export] public Texture2D Icon;
        [Export] public string Name;
        [Export(PropertyHint.MultilineText)] public string Description;
    }
}
