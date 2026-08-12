using Godot;
using System.Collections.Generic;

namespace SunriseSunset
{
    public partial class DrodownControl : HBoxContainer
    {
        [Export] public Label NameLabel;
        [Export] public OptionButton OptionButton;

        public void Apply(
            string configName,
            List<string> options,
            int selectedIndex)
        {
            NameLabel.Text = configName;
            OptionButton.Clear();

            foreach (var option in options)
            {
                OptionButton.AddItem(option);
            }

            OptionButton.Select(selectedIndex);
        }
    }
}