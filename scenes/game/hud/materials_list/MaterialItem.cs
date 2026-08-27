using Godot;
using SunriseSunset.Definitions;
using System;

namespace SunriseRunset
{
    public partial class MaterialItem : HBoxContainer
    {
        [Export] public TextureRect Icon;
        [Export] public Label NameLabel;
        [Export] public Label CountLabel;

        public void Apply(Good good, int count)
        {
            Icon.Texture = good.Icon;
            NameLabel.Text = good.Name;
            CountLabel.Text = count.ToString();
        }
    }
}