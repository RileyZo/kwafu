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

        [Export] private Button ApplyButton;
        [Export] private VBoxContainer SettingsContainer;

        [Export] private PackedScene DropdownControlScene;
        [Export] private PackedScene SliderControlScene;

        private readonly Dictionary<string, Control> _controlMap = new();
        private readonly Dictionary<string, ConfigItem> _configItems = new();
        private readonly Dictionary<string, object> _initialValues = new();

        private ConfirmationDialog _currentDialog;

        private bool _hasUnappliedChanges;
        private bool _hasUnsavedChanges;
        private bool _isUpdatingUI;

        public override void _Ready()
        {
            ConfigService.Instance.ConfigValueChanged += OnConfigValueChanged;
            ConfigService.Instance.ConfigStaged += OnConfigStaged;

            CacheConfigItems();
            GenerateControls();
            SaveInitialValues();
            UpdateButtonVisibility();
        }

        private void CacheConfigItems()
        {
            _configItems.Clear();

            foreach (var (key, item, _) in ConfigService.Instance.GetAllConfigItems())
            {
                _configItems[key] = item;
            }
        }

        private void GenerateControls()
        {
            foreach (var (key, item, _) in ConfigService.Instance.GetAllConfigItems())
            {
                switch (item)
                {
                    case DropdownConfigItem<int> dropdownItem:
                        CreateDropdown(key, dropdownItem);
                        break;

                    case SliderConfigItem sliderItem:
                        CreateSlider(key, sliderItem);
                        break;
                }
            }
        }

        private void CreateDropdown(string key, DropdownConfigItem<int> item)
        {
            var control = DropdownControlScene.Instantiate<DrodownControl>();
            SettingsContainer.AddChild(control);

            int currentValue = ConfigService.Instance.GetValue<int>(key);
            List<string> optionNames = item.DropdownOptions.Select(option => option.Key).ToList();

            int selectedIndex = item.DropdownOptions.FindIndex(option => option.Value == currentValue);

            control.Apply(item.Name, optionNames, selectedIndex);

            control.OptionButton.ItemSelected += index =>
            {
                if (_isUpdatingUI) return;

                int value = item.DropdownOptions[(int)index].Value;
                ConfigService.Instance.SetValue(key, value);
            };

            _controlMap[key] = control;
        }

        private void CreateSlider(string key, SliderConfigItem item)
        {
            var control = SliderControlScene.Instantiate<SliderControl>();
            SettingsContainer.AddChild(control);

            float currentValue = ConfigService.Instance.GetValue<float>(key);
            control.Apply(item.Name, currentValue);

            control.Slider.ValueChanged += value =>
            {
                if (_isUpdatingUI) return;

                float floatValue = (float)value;

                ConfigService.Instance.SetValue(key, floatValue);
                control.UpdateCurrentValueLabel(floatValue);
            };

            _controlMap[key] = control;
        }

        private void UpdateUI(string key)
        {
            if (!_controlMap.TryGetValue(key, out Control control))
            {
                return;
            }

            ConfigItem item = _configItems[key];
            _isUpdatingUI = true;

            switch (control)
            {
                case DrodownControl dropdown:
                {
                    var dropdownItem = (DropdownConfigItem<int>)item;
                    int currentValue = ConfigService.Instance.GetValue<int>(key);
                    int selectedIndex = dropdownItem.DropdownOptions.FindIndex
                    (
                        option => option.Value == currentValue
                    );

                    dropdown.OptionButton.Select(selectedIndex);
                    break;
                }

                case SliderControl slider:
                {
                    float currentValue = ConfigService.Instance.GetValue<float>(key);
                    slider.SetValueWithoutSignal(currentValue);
                    break;
                }
            }

            _isUpdatingUI = false;
        }

        private void RefreshAllUI()
        {
            foreach (string key in _controlMap.Keys)
            {
                UpdateUI(key);
            }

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

        private bool HasChangesFromInitial()
        {
            foreach (var (key, item, _) in ConfigService.Instance.GetAllConfigItems())
            {
                if (!_initialValues.TryGetValue(key, out object initialValue))
                {
                    return true;
                }

                if (!Equals(item.GetValue(), initialValue))
                {
                    return true;
                }
            }

            return false;
        }

        private bool HasUnsavedChanges()
        {
            return _hasUnsavedChanges || HasChangesFromInitial();
        }

        private void UpdateButtonVisibility()
        {
            ApplyButton.Visible = _hasUnappliedChanges;
        }

        private void MarkValueChanged()
        {
            _hasUnappliedChanges = true;
            _hasUnsavedChanges = true;

            UpdateButtonVisibility();
        }

        private void OnConfigValueChanged(string key, Variant newValue)
        {
            UpdateUI(key);
        }

        private void OnConfigStaged(string key, Variant newValue)
        {
            MarkValueChanged();
        }

        private void OnApplyButtonPressed()
        {
            ConfigService.Instance.ApplyStagedChanges();

            _hasUnappliedChanges = false;
            UpdateButtonVisibility();

            EmitSignal(SignalName.ApplyRequested);
        }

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
            if (_currentDialog != null)
            {
                return;
            }

            var dialog = new ConfirmationDialog
            {
                Title = "确认恢复",
                DialogText = "确定要恢复所有设置为默认值吗？当前修改将丢失。",
                OkButtonText = "恢复",
                CancelButtonText = "取消"
            };

            dialog.Confirmed += () =>
            {
                ConfigService.Instance.ResetAllToDefaults();

                _hasUnappliedChanges = true;
                _hasUnsavedChanges = true;

                RefreshAllUI();

                EmitSignal(SignalName.ResetRequested);
                CleanupDialog(dialog);
            };

            dialog.Canceled += () => CleanupDialog(dialog);
            dialog.CloseRequested += () => CleanupDialog(dialog);

            _currentDialog = dialog;

            AddChild(dialog);
            dialog.PopupCentered();
        }

        private void OnBackButtonPressed()
        {
            if (!HasUnsavedChanges())
            {
                ClosePage();
                return;
            }

            if (_currentDialog != null)
            {
                return;
            }

            var dialog = new ConfirmationDialog
            {
                Title = "未保存的修改",
                DialogText = "您有未保存的修改，确定要退出吗？",
                OkButtonText = "退出",
                CancelButtonText = "取消"
            };

            dialog.Confirmed += () =>
            {
                CleanupDialog(dialog);
                ClosePage();
            };

            dialog.Canceled += () => CleanupDialog(dialog);
            dialog.CloseRequested += () => CleanupDialog(dialog);

            _currentDialog = dialog;

            AddChild(dialog);
            dialog.PopupCentered();
        }

        private void CleanupDialog(ConfirmationDialog dialog)
        {
            if (_currentDialog == dialog)
            {
                _currentDialog = null;
            }

            dialog.QueueFree();
        }

        private void ClosePage()
        {
            EmitSignal(SignalName.PageClosed);
        }

        public override void _ExitTree()
        {
            if (ConfigService.Instance == null)
            {
                return;
            }

            ConfigService.Instance.ConfigValueChanged -= OnConfigValueChanged;
            ConfigService.Instance.ConfigStaged -= OnConfigStaged;
        }
    }
}