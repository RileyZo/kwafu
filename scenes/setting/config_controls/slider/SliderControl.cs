using Godot;

namespace SunriseSunset
{
	public partial class SliderControl : HBoxContainer
	{
		[Export] public Label ConfigName;
		[Export] public HSlider Slider;
		[Export] public Label CurrentValue;

		public void Apply(string configName, float currentValue)
		{
			ConfigName.Text = configName;
			Slider.Value = currentValue;
			UpdateCurrentValueLabel(currentValue);
		}

		private void UpdateCurrentValueLabel(float value)
        {
            CurrentValue.Text = $"{value * 100:F0}%";
        }
		
	}
}
