using Godot;
using System.Collections.Generic;

namespace SunriseSunset
{
    public partial class SettingsPageController : Control
    {
        [Signal] public delegate void PageClosedEventHandler();
        [Signal] public delegate void SaveRequestedEventHandler();
        [Signal] public delegate void ApplyRequestedEventHandler();
        [Signal] public delegate void ResetRequestedEventHandler();

        [Export] private OptionButton DisplayModeOptionButton;
        [Export] private VBoxContainer SettingsContainer;
        [Export] private Button BackButton;
        [Export] private Button SaveButton;
        [Export] private Button ApplyButton;
        [Export] private Button RecoverButton;

        private Dictionary<string, Control> _controlMap = new();
        
        private Dictionary<CheckBox, BaseButton.ToggledEventHandler> _checkHandlers = new();
        private Dictionary<SpinBox, SpinBox.ValueChangedEventHandler> _spinHandlers = new();
        private Dictionary<LineEdit, LineEdit.TextChangedEventHandler> _lineEditHandlers = new();

        private bool _isDisplayModeSetup = false;
        private bool _hasUnsavedChanges = false;
        private ConfirmationDialog _currentDialog = null;
        private bool _isDialogOpen = false;

        public override void _Ready()
        {
            if (!ConfigService.IsInitialized)
            {
                ConfigService.Initialize();
            }

            // 订阅静态事件
            ConfigService.ConfigValueChanged += OnConfigValueChanged;
            ConfigService.ConfigStaged += OnConfigStaged;

            BuildSettingsUI();
            SetupDisplayModeOptions();
            RefreshCurrentDisplayMode();

            BackButton.Pressed += OnBackButtonPressed;
            SaveButton.Pressed += OnSaveButtonPressed;
            ApplyButton.Pressed += OnApplyButtonPressed;
            RecoverButton.Pressed += OnRecoverButtonPressed;
        }

        //显示模式相关方法

        private void SetupDisplayModeOptions()
        {
            if (_isDisplayModeSetup)
            {
                DisplayModeOptionButton.ItemSelected -= OnDisplayModeSelected;
            }
            DisplayModeOptionButton.Clear();
            DisplayModeOptionButton.AddItem("窗口", 0);
            DisplayModeOptionButton.AddItem("全屏", 1);
            DisplayModeOptionButton.AddItem("最大化", 2);

            DisplayModeOptionButton.ItemSelected += OnDisplayModeSelected;
            _isDisplayModeSetup = true;
        }

        private void RefreshCurrentDisplayMode()
        {
            if (DisplayModeOptionButton == null) return;
            int savedMode = ConfigService.GetValue<int>("display_mode", 0);
            DisplayModeOptionButton.Select(savedMode);
        }

        private void OnDisplayModeSelected(long index)
        {
            ConfigService.SetValue<int>("display_mode", (int)index);
        }

        //UI构建相关方法

        private void BuildSettingsUI()
        {
            if (SettingsContainer == null) return;

            //清理旧控件
            foreach (var kvp in _controlMap)
            {
                if (kvp.Value != null && kvp.Value.GetParent() == SettingsContainer)
                {
                    SettingsContainer.RemoveChild(kvp.Value);
                    kvp.Value.QueueFree();
                }
            }
            _controlMap.Clear();
            _checkHandlers.Clear();
            _spinHandlers.Clear();
            _lineEditHandlers.Clear();

            var items = ConfigService.GetDisplayableItems();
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

        //控件事件处理

        private void OnCheckBoxToggled(bool pressed, string key)
        {
            ConfigService.SetValue(key, pressed);
        }

        private void OnSpinBoxValueChanged(double value, string key)
        {
            var configItem = ConfigService.GetConfig(key);
            if (configItem == null) return;
            
            if (configItem.Value.VariantType == Variant.Type.Int)
            {
                ConfigService.SetValue(key, (int)value);
            }
            else
            {
                ConfigService.SetValueFromObject(key, value);
            }
        }

        private void OnLineEditTextChanged(string newText, string key)
        {
            ConfigService.SetValueFromObject(key, newText);
        }

        //配置事件处理 

        private void OnConfigValueChanged(string key, Variant newValue)
        {
            if (key == "display_mode")
            {
                    DisplayModeOptionButton.Select(newValue.As<int>());
            }
            
            if (_controlMap.TryGetValue(key, out var control))
                UpdateControlValue(key, newValue);
        }

        private void OnConfigStaged(string key, Variant newValue)
        {
            _hasUnsavedChanges = true;
        }

        //按钮功能

        private void OnApplyButtonPressed()
        {
            ConfigService.ApplyStagedChanges();
            _hasUnsavedChanges = false;
            EmitSignal(SignalName.ApplyRequested);
        }

        private void OnSaveButtonPressed()
        {
            ConfigService.ApplyStagedChanges();
            ConfigService.SaveConfigs();
            _hasUnsavedChanges = false;
            EmitSignal(SignalName.SaveRequested);
            ClosePage();
        }
private Theme CreateDialogTheme()
{
    var theme = new Theme();

            
    var styleBox = new StyleBoxFlat
    {
        BgColor = new Color("#000000"), //背景颜色
        BorderColor = new Color(0.435f, 0.765f, 0.875f), //边框颜色
        BorderWidthBottom = 2,
        BorderWidthTop = 2,
        BorderWidthLeft = 2,
        BorderWidthRight = 2,
        CornerRadiusBottomLeft = 8,
        CornerRadiusBottomRight = 8,
        CornerRadiusTopLeft = 8,
        CornerRadiusTopRight = 8,
        ContentMarginBottom = 10,                                // 底部内边距
        ContentMarginTop = 10,                                   // 顶部内边距
        ContentMarginLeft = 15,                                  // 左侧内边距
        ContentMarginRight = 15,                                 // 右侧内边距
    };
    theme.SetStylebox("panel", "Window", styleBox);
            
    return theme;
}
        private void OnRecoverButtonPressed()
        {
            if (_isDialogOpen) return;
            CleanupDialog();
            
            var confirmDialog = new ConfirmationDialog
            {
                Title = "确认恢复",
                DialogText = "确定要恢复所有设置为默认值吗？当前修改将丢失。",
                OkButtonText = "恢复",
                CancelButtonText = "取消",
                Size = (Vector2I)new Vector2(400, 200),
                Theme = CreateDialogTheme()
            };
            
            _isDialogOpen = true;
            
            confirmDialog.Confirmed += () => {
                ConfigService.ResetAllToDefaults();
                _hasUnsavedChanges = false;
                RefreshUI();
                EmitSignal(SignalName.ResetRequested);
                _isDialogOpen = false;
                CleanupDialog();
            };
            
            confirmDialog.Canceled += () => {
                _isDialogOpen = false;
                CleanupDialog();
            };
            
            confirmDialog.CloseRequested += () => {
                _isDialogOpen = false;
                CleanupDialog();
            };
            
            AddChild(confirmDialog);
            _currentDialog = confirmDialog;
            confirmDialog.PopupCentered();
        }

        private void OnBackButtonPressed()
        {
            if (_hasUnsavedChanges)
            {
                if (_isDialogOpen) return;
                CleanupDialog();
                
                var confirmDialog = new ConfirmationDialog
                {
                    Title = "未保存的修改",
                    DialogText = "您有未保存的修改，确定要退出吗？所有更改将丢失。",
                    OkButtonText = "退出",
                    CancelButtonText = "取消",
                    Size = (Vector2I)new Vector2(400, 200),
                    Theme = CreateDialogTheme()
                };
                
                _isDialogOpen = true;
                
                confirmDialog.Confirmed += () => {
                    ClosePage();
                    _isDialogOpen = false;
                    CleanupDialog();
                };
                
                confirmDialog.Canceled += () => {
                    _isDialogOpen = false;
                    CleanupDialog();
                };
                
                confirmDialog.CloseRequested += () => {
                    _isDialogOpen = false;
                    CleanupDialog();
                };
                
                AddChild(confirmDialog);
                _currentDialog = confirmDialog;
                confirmDialog.PopupCentered();
            }
            else
            {
                ClosePage();
            }
        }

        private void CleanupDialog()//清理对话框
        {
            if (_currentDialog != null && IsInstanceValid(_currentDialog))
            {
                if (_currentDialog.GetParent() != null)
                {
                    _currentDialog.GetParent().RemoveChild(_currentDialog);
                }
                _currentDialog.QueueFree();
                _currentDialog = null;
            }
        }

        private void ClosePage()
        {
            EmitSignal(SignalName.PageClosed);
        }

        private void RefreshUI()
        {
            RefreshCurrentDisplayMode();
            
            var items = ConfigService.GetDisplayableItems();
            foreach (var (key, item) in items)
            {
                if (key == "display_mode") continue;
                if (_controlMap.TryGetValue(key, out var control))
                {
                    UpdateControlValue(key, item.Value);
                }
            }
        }

        public override void _ExitTree()
        {
            CleanupDialog();
            
            // 取消订阅静态事件
            ConfigService.ConfigValueChanged -= OnConfigValueChanged;
            ConfigService.ConfigStaged -= OnConfigStaged;
            DisplayModeOptionButton.ItemSelected -= OnDisplayModeSelected;
            BackButton.Pressed -= OnBackButtonPressed;
            SaveButton.Pressed -= OnSaveButtonPressed;
            ApplyButton.Pressed -= OnApplyButtonPressed;
            RecoverButton.Pressed -= OnRecoverButtonPressed;
            
            foreach (var kvp in _checkHandlers)
            {
                if (kvp.Key != null)
                    kvp.Key.Toggled -= kvp.Value;
            }
            _checkHandlers.Clear();
            
            foreach (var kvp in _spinHandlers)
            {
                if (kvp.Key != null)
                    kvp.Key.ValueChanged -= kvp.Value;
            }
            _spinHandlers.Clear();
            
            foreach (var kvp in _lineEditHandlers)
            {
                if (kvp.Key != null)
                    kvp.Key.TextChanged -= kvp.Value;
            }
            _lineEditHandlers.Clear();
            
            base._ExitTree();
        }
    }
}