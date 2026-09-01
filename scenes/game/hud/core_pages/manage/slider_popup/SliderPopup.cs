using Godot;

namespace SunriseSunset
{
    public partial class SliderPopup : PopupPanel
    {
        [Signal] public delegate void ConfirmedEventHandler(int amount);
        [Signal] public delegate void CanceledEventHandler();

        [Export] private SliderControl SliderControl;
        [Export] private Button ConfirmButton;
        [Export] private Button CancelButton;
        [Export] private Label TitleLabel;

        public override void _Ready()
        {
            SliderControl.Slider.ValueChanged += OnSliderValueChanged;
        }

        /// <summary>
        /// 设置弹窗参数并显示。
        /// </summary>
        public void ShowPopup(string title, int maxAmount, int minAmount = 1)
        {
            TitleLabel.Text = "请选择要交换的数量";
            SliderControl.ConfigName.Text = title;
            SliderControl.Slider.MinValue = minAmount;
            SliderControl.Slider.MaxValue = maxAmount;
            SliderControl.Slider.Value = minAmount;
            SliderControl.SetValueWithoutSignal(minAmount);
            SliderControl.CurrentValue.Text = minAmount.ToString();

            Popup();
        }

        private void OnSliderValueChanged(double value)
        {
            int intValue = (int)value;
            SliderControl.CurrentValue.Text = intValue.ToString();
        }

        private void OnConfirmPressed()
        {
            int amount = (int)SliderControl.Slider.Value;
            EmitSignal(SignalName.Confirmed, amount);
            Hide();
        }

        private void OnCancelPressed()
        {
            EmitSignal(SignalName.Canceled);
            Hide();
        }
    }
}