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

        [Export] private DrodownControl DisplayControl;
        [Export] private  DrodownControl FpsControl;
        [Export] private SliderControl MusicVolumeControl;
        [Export] private SliderControl SoundVolumeControl;
        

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
            BindExistingControls();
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

        private void BindExistingControls()
        {
            BindDropdown("display_mode", DisplayControl);
            BindDropdown("fps_limit", FpsControl);
            BindSlider("music_volume", MusicVolumeControl);
            BindSlider("sfx_volume", SoundVolumeControl);
        }

        private void BindDropdown(
            string key,
            DrodownControl control)
        {
            if (!TryGetConfigItem<DropdownConfigItem<int>>(key,out var item))         
            {
                return;
            }

            var currentValue =ConfigService.Instance.GetValue<int>(key);
                
            var options = item.DropdownOptions.Select(option => option.Key).ToList();
                
            var selectedIndex = item.DropdownOptions.FindIndex(option => option.Value == currentValue);
                
            control.Apply(item.Name,options,selectedIndex >= 0 ? selectedIndex : 0);
                
            control.OptionButton.ItemSelected += index =>
            {
                if (_isUpdatingUI)
                    return;

                var optionIndex = (int)index;

                if (optionIndex < 0 || optionIndex >= item.DropdownOptions.Count)
                {
                    return;
                }

                var value = item.DropdownOptions[optionIndex].Value;

                ConfigService.Instance.SetValue(key, value);
            };

            _controlMap[key] = control;
        }

        private void BindSlider(string key,SliderControl control)   
        {
            if (!TryGetConfigItem<SliderConfigItem>(key,out var item))                                              
                return;
            
            var currentValue =ConfigService.Instance.GetValue<float>(key);
                
            control.Apply(item.Name, currentValue);

            control.Slider.ValueChanged += value =>
            {
                if (_isUpdatingUI)
                    return;

                var floatValue = (float)value;

                ConfigService.Instance.SetValue(key,floatValue);
                    
                control.CurrentValue.Text = $"{floatValue * 100:F0}%";                 
            };

            _controlMap[key] = control;
        }

        private bool TryGetConfigItem<T>(string key,out T item)where T : ConfigItem
            
        {
            if (_configItems.TryGetValue(key, out var configItem) &&configItem is T typedItem)
            {
                item = typedItem;
                return true;
            }

            item = null;
            return false;
        }

        private void UpdateUI(string key)
        {
            if (!_controlMap.TryGetValue(key, out var control))
                return;

            if (!_configItems.TryGetValue(key, out var item))
                return;

            _isUpdatingUI = true;

            try
            {
                switch (control)
                {
                    case DrodownControl dropdown
                        when item is DropdownConfigItem<int> dropdownItem:
                    {
                        var currentValue =
                            ConfigService.Instance.GetValue<int>(key);

                        var selectedIndex =
                            dropdownItem.DropdownOptions.FindIndex(
                                option =>
                                    option.Value == currentValue);

                        if (selectedIndex >= 0)
                        {
                            dropdown.OptionButton.Select(
                                selectedIndex);
                        }

                        break;
                    }

                    case SliderControl slider:
                    {
                        var currentValue = ConfigService.Instance.GetValue<float>(key);
                         
                        slider.Slider.SetValueNoSignal(currentValue);
                            
                        slider.CurrentValue.Text = $"{currentValue * 100:F0}%";
                            
                        break;
                    }
                }
            }
            finally
            {
                _isUpdatingUI = false;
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
                if (!_initialValues.TryGetValue(key,out var initialValue))     
                {
                    return true;
                }
                if (!Equals(item.GetValue(), initialValue))
                    return true;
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

        private void OnConfigValueChanged(string key,Variant newValue)
        {
            UpdateUI(key);
        }

        private void OnConfigStaged(string key,Variant newValue)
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
                return;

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
            dialog.CloseRequested += () =>CleanupDialog(dialog);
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
                return;

            var dialog = new ConfirmationDialog
            {
                Title = "未保存的修改",
                DialogText = "您有未保存的修改，确定要退出吗？所有更改将丢失。",
                OkButtonText = "退出",
                CancelButtonText = "取消"
            };

            dialog.Confirmed += () =>
            {
                CleanupDialog(dialog);
                ClosePage();
            };

            dialog.Canceled += () => CleanupDialog(dialog);
            dialog.CloseRequested += () =>CleanupDialog(dialog);
            _currentDialog = dialog;
            AddChild(dialog);
            dialog.PopupCentered();
        }

        private void CleanupDialog(ConfirmationDialog dialog)
        {
            if (!IsInstanceValid(dialog))
                return;

            if (_currentDialog == dialog)
                _currentDialog = null;

            dialog.QueueFree();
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