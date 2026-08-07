using Godot;
using System.Collections.Generic;

namespace SunriseSunset
{
    public partial class SettingsPageController : Control
    {
        [Signal] public delegate void PageClosedEventHandler();

        [Export] private OptionButton DisplayModeOptionButton;
        [Export] private VBoxContainer SettingsContainer;
        [Export] private Button BackButton;

        private ConfigService _configService;
        private Dictionary<string, Control> _controlMap = new();
        
        private Dictionary<CheckBox, BaseButton.ToggledEventHandler> _checkHandlers = new();
        private Dictionary<SpinBox, SpinBox.ValueChangedEventHandler> _spinHandlers = new();
        private Dictionary<LineEdit, LineEdit.TextChangedEventHandler> _lineEditHandlers = new();

        public override void _Ready()
        {
            _configService = ConfigService.Instance;

            _configService.ConfigValueChanged += OnConfigValueChanged;
            TreeExiting += () => _configService.ConfigValueChanged -= OnConfigValueChanged;

            BuildSettingsUI();
            SetupDisplayModeOptions();
            RefreshCurrentDisplayMode();
            BackButton.Pressed += OnBackButtonPressed;
        }

        private void SetupDisplayModeOptions()
        {

            DisplayModeOptionButton.ItemSelected -= OnDisplayModeSelected;
            
            DisplayModeOptionButton.Clear();
            DisplayModeOptionButton.AddItem("窗口", 0);
            DisplayModeOptionButton.AddItem("全屏", 1);
            DisplayModeOptionButton.AddItem("最大化", 2);

            DisplayModeOptionButton.ItemSelected += OnDisplayModeSelected;
        }

        private void RefreshCurrentDisplayMode()
        {
            int savedMode = _configService.GetValue<int>("display_mode", 0);
            DisplayModeOptionButton.Select(savedMode);
        }

        private void OnDisplayModeSelected(long index)
        {                     
            _configService.SetValue<int>("display_mode", (int)index);
            
        }

        private void BuildSettingsUI()
        {
            foreach (var kvp in _controlMap)
            {
                if (kvp.Value != null && kvp.Value.GetParent() == SettingsContainer)
                {
                    kvp.Value.QueueFree();
                }
            }
            _controlMap.Clear();
            _checkHandlers.Clear();
            _spinHandlers.Clear();
            _lineEditHandlers.Clear();

            var items = _configService.GetDisplayableItems();
            foreach (var (key, item) in items)
            {
                if (key == "display_mode") continue;
                
                var control = CreateControlForConfig(key, item);
                if (control != null)
                {
                    SettingsContainer.AddChild(control);
                    _controlMap[key] = control;
                    UpdateControlValue(key, item.Value);
                }
            }
        }

        private Control CreateControlForConfig(string key, ConfigItem item)
        {
            var valueType = item.Value.VariantType;

            if (valueType == Variant.Type.Bool)
            {
                var check = new CheckBox
                {
                    Text = item.Name,
                    ButtonPressed = item.Value.As<bool>()
                };
                
                BaseButton.ToggledEventHandler handler = (bool pressed) => OnCheckBoxToggled(pressed, key);
                check.Toggled += handler;
                _checkHandlers[check] = handler;
                
                return check;
            }
            else if (valueType == Variant.Type.Int || valueType == Variant.Type.Float)
            {
                var spin = new SpinBox
                {
                    Value = valueType == Variant.Type.Int ? item.Value.As<int>() : item.Value.As<float>(),
                    MinValue = 0,
                    MaxValue = valueType == Variant.Type.Int ? 100 : 1,
                    Step = valueType == Variant.Type.Int ? 1 : 0.1
                };
                
                SpinBox.ValueChangedEventHandler handler = (double value) => OnSpinBoxValueChanged(value, key);
                spin.ValueChanged += handler;
                _spinHandlers[spin] = handler;
                
                return spin;
            }
            else if (valueType == Variant.Type.String)
            {
                var lineEdit = new LineEdit
                {
                    Text = item.Value.As<string>(),
                    PlaceholderText = item.Description
                };
                
                LineEdit.TextChangedEventHandler handler = (string newText) => OnLineEditTextChanged(newText, key);
                lineEdit.TextChanged += handler;
                _lineEditHandlers[lineEdit] = handler;
                
                return lineEdit;
            }

            return null;
        }

        private void OnCheckBoxToggled(bool pressed, string key)
        {
            _configService.SetValue(key, pressed);
        }

        private void OnSpinBoxValueChanged(double value, string key)
        {
            // 根据配置类型保存
            var configItem = _configService.GetConfig(key);
            if (configItem != null && configItem.Value.VariantType == Variant.Type.Int)
            {
                _configService.SetValue(key, (int)value);
            }
            else
            {
                _configService.SetValueFromObject(key, value);
            }
        }

        private void OnLineEditTextChanged(string newText, string key)
        {
            _configService.SetValueFromObject(key, newText);
        }

        private void OnConfigValueChanged(string key, Variant newValue)
        {
            // 更新显示模式
            if (key == "display_mode")
            {
                DisplayModeOptionButton.Select(newValue.As<int>());
                return;
            }
            
            // 更新其他控件
            if (_controlMap.TryGetValue(key, out var control))
                UpdateControlValue(key, newValue);
        }

        private void UpdateControlValue(string key, Variant value)
        {
            if (!_controlMap.TryGetValue(key, out var control)) return;
            
            var valueType = value.VariantType;
            if (control is CheckBox check && valueType == Variant.Type.Bool)
                check.ButtonPressed = value.As<bool>();
            else if (control is SpinBox spin)
                spin.Value = value.As<double>();
            else if (control is LineEdit lineEdit && valueType == Variant.Type.String)
                lineEdit.Text = value.As<string>();
        }

        private void OnBackButtonPressed()
        {
            EmitSignal(SignalName.PageClosed);
        }

        public override void _ExitTree()
        {
            base._ExitTree();
                
            DisplayModeOptionButton.ItemSelected -= OnDisplayModeSelected;
            
            foreach (var kvp in _checkHandlers)
            {
                kvp.Key.Toggled -= kvp.Value;
            }
            _checkHandlers.Clear();
            
            foreach (var kvp in _spinHandlers)
            {
                kvp.Key.ValueChanged -= kvp.Value;
            }
            _spinHandlers.Clear();
            
            foreach (var kvp in _lineEditHandlers)
            {
                kvp.Key.TextChanged -= kvp.Value;
            }
            _lineEditHandlers.Clear();
        }
    }
}