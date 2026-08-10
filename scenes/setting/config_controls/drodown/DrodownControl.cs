using Godot;
using SunriseSunset;
using System.Collections.Generic;

namespace SunriseSunset
{
	public partial class DrodownControl : HBoxContainer
	{
		[Signal] public delegate void SelectedEventHandler(int index);

		[Export] public Label NameLabel;
		[Export] public OptionButton OptionButton;

		public void Apply(string configName, List<string> options, int selected)
		{
			NameLabel.Text = configName;
			foreach (var option in options)
			{
				OptionButton.AddItem(option);
			}
			OptionButton.Select(selected);
		}
	}
}
