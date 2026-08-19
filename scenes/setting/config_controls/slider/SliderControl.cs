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
            SetValueWithoutSignal(currentValue);
        }

        public void SetValueWithoutSignal(float value)
        {
            Slider.SetValueNoSignal(value);
            UpdateCurrentValueLabel(value);
        }

        public void UpdateCurrentValueLabel(float value)
        {
            CurrentValue.Text = $"{value * 100:F0}";
        }
        public float GetValue()
        {
            return (float)Slider.Value;
        }
    }
}