using Godot;
using Godot.Collections;
using SunriseSunset.Definitions;
using System;

namespace SunriseRunset
{
    public partial class GoodItem : Control
    {
        [Export] public TextureRect Icon;
        [Export] public Label NameLabel;
        [Export] public Label CountLabel;

        public void ShowGoodAndCount(Good good, int count)
        {
            ShowGoodName(good.Icon, good.Name);
            CountLabel.Text = count.ToString();
        }
        public void ShowGoodAndCountMax(Good good, int count,int MaxCapacity)
        {
            ShowGoodName(good.Icon, good.Name);
            CountLabel.Text = count + "/" + MaxCapacity;
        }

        public void ShowDeliveryProgress(Good good, int totalCount, int deliveredCount)
        {
            ShowGoodName(good.Icon, good.Name);
            CountLabel.Text = $"{deliveredCount}/{totalCount}";
        }

        private void ShowGoodName(Texture2D icon, string name)
        {
            Icon.Texture = icon;
            NameLabel.Text = name;
        }
    }
}