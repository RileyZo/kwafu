using Godot;
using System.Collections.Generic;
using System.Linq;

namespace SunriseSunset
{
    public partial class SettingsPageController : Control
    {
        [Signal] public delegate void PageClosedEventHandler();
        [Signal] public delegate void SaveRequestedEventHandler();
        [Signal] public delegate void ApplyRequestedEventHandler();
        [Signal] public delegate void ResetRequestedEventHandler();

        [Export] private VBoxContainer SettingsContainer;
        [Export] private Button ApplyButton;
        [Export] private Button SaveButton;
        [Export] private Button ResetButton;
        [Export] private Button BackButton;
        [Export] private PackedScene DropdownControlScene;
        [Export] private PackedScene SliderControlScene;

        private Dictionary<string, Control> _controlMap = new();
        private Dictionary<string, string> _itemToSetMap = new();
        private Dictionary<string, object> _initialValues = new();
        private ConfirmationDialog _currentDialog;

        private bool _hasUnappliedChanges = false; // 有修改但未应用
        private bool _hasUnsavedChanges = false;   // 有修改但未保存

        public override void _Ready()
        {
            ApplyButton.Pressed += OnApplyButtonPressed;
            SaveButton.Pressed += OnSaveButtonPressed;
            ResetButton.Pressed += OnResetButtonPressed;
            BackButton.Pressed += OnBackButtonPressed;

            ConfigService.Instance.ConfigValueChanged += OnConfigValueChanged;
            ConfigService.Instance.ConfigStaged += OnConfigStaged;

            BuildSettingsUI();
            SaveInitialValues();
            UpdateButtonVisibility();
        }

        private void SaveInitialValues()
        {
            _initialValues.Clear();

            foreach (var (key, item, _) in ConfigService.Instance.GetAllConfigItems())
            {
                _initialValues[key] = item.GetValue();
            }
        }

        // 检查当前值是否与初始值不同
        private bool HasChangesFromInitial()
        {
            foreach (var (key, item, _) in ConfigService.Instance.GetAllConfigItems())
            {
                var currentValue = item.GetValue();
                if (!Equals(currentValue, _initialValues[key]))
                    return true;
            }
            return false;
        }

        // 是否有未保存的更改
        private bool HasUnsavedChanges()
        {
            return _hasUnsavedChanges || HasChangesFromInitial();
        }

        // 更新应用按钮可见性
        private void UpdateButtonVisibility()
        {
            // 应用按钮：有未应用的修改时显示
            ApplyButton.Visible = _hasUnappliedChanges;
        }

        // 标记值已修改
        private void MarkValueChanged()
        {
            _hasUnappliedChanges = true;
            _hasUnsavedChanges = true;
            UpdateButtonVisibility();
        }

        private void BuildSettingsUI()
        {
            ClearOldControls();

            foreach (var (key, item, setName) in ConfigService.Instance.GetAllConfigItems())
            {
                var control = CreateControlForItem(key, item);
                SettingsContainer.AddChild(control);
                _controlMap[key] = control;
                _itemToSetMap[key] = setName;
            }
        }

        private Control CreateControlForItem(string key, ConfigItem item)
        {
            switch (item)
            {
                case DropdownConfigItem<int> dropdownItem:
                    return CreateDropdownControl(key, dropdownItem);
                case SliderConfigItem sliderItem:
                    return CreateSliderControl(key, sliderItem);
                default:
                    return null;
            }
        }

        private Control CreateDropdownControl(string key, DropdownConfigItem<int> item)
        {
            var control = DropdownControlScene.Instantiate<DrodownControl>();
            var currentValue = ConfigService.Instance.GetValue<int>(key);
            
            var options = item.DropdownOptions.Select(opt => opt.Key).ToList();
            int selectedIndex = options.FindIndex(opt => 
                item.DropdownOptions[options.IndexOf(opt)].Value == currentValue);
            if (selectedIndex == -1) selectedIndex = 0;
            
            control.Apply(item.Name, options, selectedIndex);
            
            control.OptionButton.ItemSelected += (index) => {
                int intIndex = (int)index;
                if (intIndex >= 0 && intIndex < item.DropdownOptions.Count)
                {
                    int value = item.DropdownOptions[intIndex].Value;
                    ConfigService.Instance.SetValue(key, value);
                    MarkValueChanged();
                }
            };
            
            return control;
        }

        private Control CreateSliderControl(string key, SliderConfigItem item)
        {
            var control = SliderControlScene.Instantiate<SliderControl>();
            var currentValue = ConfigService.Instance.GetValue<float>(key);
            
            control.Apply(item.Name, currentValue);
            
            control.Slider.ValueChanged += (value) => {
                float floatVal = (float)value;
                ConfigService.Instance.SetValue(key, floatVal);
                control.CurrentValue.Text = $"{floatVal * 100:F0}%";
                MarkValueChanged();
            };
            
            return control;
        }

        private void UpdateUI(string key)
        {
            if (!_controlMap.TryGetValue(key, out var control)) return;

            var item = ConfigService.Instance.GetAllConfigItems()
                .FirstOrDefault(x => x.Key == key).Item;
            if (item == null) return;

            var value = item.GetValue();

            switch (control)
            {
                case DrodownControl dropdown:
                    if (item is DropdownConfigItem<int> dropdownItem)
                    {
                        int currentValue = (int)value;
                        int selectedIndex = dropdownItem.DropdownOptions
                            .FindIndex(opt => opt.Value == currentValue);
                        if (selectedIndex >= 0)
                        {
                            dropdown.OptionButton.Select(selectedIndex);
                        }
                    }
                    break;
                case SliderControl slider:
                    float floatVal = (float)value;
                    slider.Slider.Value = floatVal;
                    slider.CurrentValue.Text = $"{floatVal * 100:F0}%";
                    break;
            }
        }

        private void RefreshAllUI()
        {
            foreach (var key in _controlMap.Keys)
            {
                UpdateUI(key);
            }
            UpdateButtonVisibility();
        }

        private void ClearOldControls()
        {
            foreach (var kvp in _controlMap)
            {
                if (kvp.Value.GetParent() == SettingsContainer)
                {
                    SettingsContainer.RemoveChild(kvp.Value);
                    kvp.Value.QueueFree();
                }
            }
            _controlMap.Clear();
            _itemToSetMap.Clear();
        }

        private void OnConfigValueChanged(string key, Variant newValue)
        {
            UpdateUI(key);
        }

        private void OnConfigStaged(string key, Variant newValue)
        {
            MarkValueChanged();
        }

        // 应用按钮：只应用配置，不清除未保存标记
        private void OnApplyButtonPressed()
        {
            ConfigService.Instance.ApplyStagedChanges();
            _hasUnappliedChanges = false; // 已应用，清除未应用标记
            UpdateButtonVisibility();
            EmitSignal(SignalName.ApplyRequested);
        }

        // 保存按钮：应用并保存，清除所有标记
        private void OnSaveButtonPressed()
        {
            ConfigService.Instance.ApplyStagedChanges();
            ConfigService.Instance.SaveConfigs();
            _hasUnappliedChanges = false;
            _hasUnsavedChanges = false;
            SaveInitialValues();
            UpdateButtonVisibility();
            EmitSignal(SignalName.SaveRequested);
            ClosePage();
        }

        private void OnResetButtonPressed()
        {
            if (_currentDialog != null) return;

            var confirmDialog = new ConfirmationDialog
            {
                Title = "确认恢复",
                DialogText = "确定要恢复所有设置为默认值吗？当前修改将丢失。",
                OkButtonText = "恢复",
                CancelButtonText = "取消"
            };
            
            confirmDialog.Confirmed += () => {
                ConfigService.Instance.ResetAllToDefaults();
                _hasUnappliedChanges = true;
                _hasUnsavedChanges = true;
                RefreshAllUI();
                SaveInitialValues();
                UpdateButtonVisibility();
                EmitSignal(SignalName.ResetRequested);
                CleanupDialog(confirmDialog);
            };
            
            confirmDialog.Canceled += () => CleanupDialog(confirmDialog);
            confirmDialog.CloseRequested += () => CleanupDialog(confirmDialog);
            
            _currentDialog = confirmDialog;
            AddChild(confirmDialog);
            confirmDialog.PopupCentered();
        }

        private void OnBackButtonPressed()
        {
            if (HasUnsavedChanges())
            {
                if (_currentDialog != null) return;

                var confirmDialog = new ConfirmationDialog
                {
                    Title = "未保存的修改",
                    DialogText = "您有未保存的修改，确定要退出吗？所有更改将丢失。",
                    OkButtonText = "退出",
                    CancelButtonText = "取消"
                };
                
                confirmDialog.Confirmed += () => {
                    CleanupDialog(confirmDialog);
                    ClosePage();
                };
                
                confirmDialog.Canceled += () => CleanupDialog(confirmDialog);
                confirmDialog.CloseRequested += () => CleanupDialog(confirmDialog);
                
                _currentDialog = confirmDialog;
                AddChild(confirmDialog);
                confirmDialog.PopupCentered();
            }
            else
            {
                ClosePage();
            }
        }

        private void CleanupDialog(ConfirmationDialog dialog)
        {
            if (dialog != null && IsInstanceValid(dialog))
            {
                if (dialog.GetParent() != null)
                {
                    dialog.GetParent().RemoveChild(dialog);
                }
                dialog.QueueFree();
                if (_currentDialog == dialog)
                    _currentDialog = null;
            }
        }

        private void ClosePage()
        {
            EmitSignal(SignalName.PageClosed);
        }

        public override void _ExitTree()
        {
            ConfigService.Instance.ConfigValueChanged -= OnConfigValueChanged;
            ConfigService.Instance.ConfigStaged -= OnConfigStaged;
        }
    }
}