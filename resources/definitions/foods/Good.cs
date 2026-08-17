using Godot;
using System;

namespace SunriseSunset.Goods
{
    [GlobalClass]
    public partial class Good : Resource
    {
        [Export] public Texture2D Icon;
        [Export] public string GoodName;
        [Export] public string Description;
    }
}
