using Godot;
using Godot.Collections;
using SunriseSunset.Definitions;
using System;

namespace SunriseRunset
{
    public partial class MaterialsList : VBoxContainer
    {
        [Export] private PackedScene MaterialItemScene;

        public void Apply(Dictionary<Good, int> goods)
        {
            foreach (Node child in GetChildren()) child.QueueFree();
            foreach (var (good, count) in goods)
            {
                MaterialItem item = MaterialItemScene.Instantiate<MaterialItem>();
                AddChild(item);
                item.Apply(good, count);
            }
        }
    }
}