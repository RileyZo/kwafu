// scenes/setting/SettingsPageController.cs
using Godot;
using System;
using System.Collections.Generic;

namespace SunriseSunset
{
    public partial class SettingsPageController : Control
    {
        [Signal] public delegate void PageClosedEventHandler();//页面关闭信号
        [Signal] public delegate void SaveRequestedEventHandler();//保存请求信号
        [Signal] public delegate void ApplyRequestedEventHandler();//应用请求信号
        [Signal] public delegate void ResetRequestedEventHandler();//重置请求信号

        [Export] private OptionButton DisplayModeOptionButton;//显示模式
        [Export] private OptionButton FpsLimitOptionButton;//帧率上限
        [Export] private VBoxContainer SettingsContainer;
        [Export] private Button BackButton;
        [Export] private Button SaveButton;
        [Export] private Button ApplyButton;
        [Export] private Button RecoverButton;

        private Dictionary<string, Control> _controlMap = new();
        private Dictionary<CheckBox, Action<bool>> _checkHandlers = new();
        private Dictionary<SpinBox, Action<double>> _spinHandlers = new();
        private Dictionary<HBoxContainer, Action<double>> _sliderHandlers = new();
        private Dictionary<LineEdit, Action<string>> _lineEditHandlers = new();

        private bool _isDisplayModeSetup = false;//判断是否已经设置了显示模式选项
        private bool _isFpsLimitSetup = false;//判断是否已经设置了帧率上限选项
        private bool _hasUnsavedChanges = false;//判断是否有未保存的更改
        private ConfirmationDialog _currentDialog = null;
        private bool _isDialogOpen = false;

        private Dictionary<Slider, Label> _sliderLabels = new();

        public override void _Ready()
        {
            if (!ConfigService.IsInitialized)
            {
                ConfigService.Initialize();//初始化
            }

            ConfigService.ConfigValueChanged += OnConfigValueChanged;
            ConfigService.ConfigStaged += OnConfigStaged;

            BuildSettingsUI();//生成ui
            SetupDisplayModeOptions();
            SetupFpsLimitOptions();
            RefreshCurrentDisplayMode();
            RefreshCurrentFpsLimit();

            BackButton.Pressed += OnBackButtonPressed;
            SaveButton.Pressed += OnSaveButtonPressed;
            ApplyButton.Pressed += OnApplyButtonPressed;
            RecoverButton.Pressed += OnRecoverButtonPressed;
        }

        //显示模式相关
        private void SetupDisplayModeOptions()
        {
            if (_isDisplayModeSetup)//如果之前设置过，先断联
            {
                DisplayModeOptionButton.ItemSelected -= OnDisplayModeSelected;
            }
            DisplayModeOptionButton.Clear();
            
            DisplayModeOptionButton.AddItem("窗口", DisplayConfigSet.MODE_WINDOWED);
            DisplayModeOptionButton.AddItem("全屏", DisplayConfigSet.MODE_FULLSCREEN);
            DisplayModeOptionButton.AddItem("最大化", DisplayConfigSet.MODE_MAXIMIZED);
            DisplayModeOptionButton.AddItem("无边框窗口", DisplayConfigSet.MODE_BORDERLESS);

            DisplayModeOptionButton.ItemSelected += OnDisplayModeSelected;
            _isDisplayModeSetup = true;
        }

        private void RefreshCurrentDisplayMode()
        {
            int savedMode = ConfigService.GetValue<int>("display_mode", 0);
            DisplayModeOptionButton.Select(savedMode);
        }

        private void OnDisplayModeSelected(long index)
        {
            ConfigService.SetValue<int>("display_mode", (int)index);
            ConfigService.ApplyDisplayConfig();
        }

        //帧率上限相关
        private void SetupFpsLimitOptions()
        {
            if (_isFpsLimitSetup)
            {
                FpsLimitOptionButton.ItemSelected -= OnFpsLimitSelected;
            }
            
            FpsLimitOptionButton.Clear();
            
            FpsLimitOptionButton.AddItem("30 FPS", FpsLimitConfigSet.FPS_30);
            FpsLimitOptionButton.AddItem("60 FPS", FpsLimitConfigSet.FPS_60);
            FpsLimitOptionButton.AddItem("120 FPS", FpsLimitConfigSet.FPS_120);
            FpsLimitOptionButton.AddItem("无限制", FpsLimitConfigSet.FPS_UNLIMITED);

            FpsLimitOptionButton.ItemSelected += OnFpsLimitSelected;
            _isFpsLimitSetup = true;
        }

        private void RefreshCurrentFpsLimit()
        {
            if (FpsLimitOptionButton == null) return;
            int fpsLimit = ConfigService.GetValue<int>("fps_limit", 0);
            FpsLimitOptionButton.Select(GetFpsOptionIndex(fpsLimit));
        }

        private int GetFpsOptionIndex(int fps)
        {
            return fps switch
            {
                
                FpsLimitConfigSet.FPS_30 => 0,
                FpsLimitConfigSet.FPS_60 => 1,
                FpsLimitConfigSet.FPS_120 => 2,
                FpsLimitConfigSet.FPS_UNLIMITED => 3,
                _ => 3
            };
        }

        private void OnFpsLimitSelected(long index)
        {
            int fps = (int)index switch
            {
                0 => FpsLimitConfigSet.FPS_30,
                1 => FpsLimitConfigSet.FPS_60,
                2 => FpsLimitConfigSet.FPS_120,
                3 => FpsLimitConfigSet.FPS_UNLIMITED,
                _ => FpsLimitConfigSet.FPS_UNLIMITED
            };
            
            ConfigService.SetValue<int>("fps_limit", fps);
            ConfigService.ApplyFpsLimitConfig();
        }

        // ============ UI构建相关 ============
        private void BuildSettingsUI()
        {
            if (SettingsContainer == null) return;
            ClearOldControls();

            var items = ConfigService.GetDisplayableItems();
            foreach (var (key, item) in items)
            {
                if (key == "display_mode" || key == "fps_limit") continue;
                
                var control = CreateControlForConfigItem(key, item);
                if (control != null)
                {
                    SettingsContainer.AddChild(control);
                    _controlMap[key] = control;
                    UpdateControlValueFromConfig(key, control);
                }
            }
        }

        private void ClearOldControls()
        {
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
            _sliderHandlers.Clear();
            _lineEditHandlers.Clear();
            _sliderLabels.Clear();
        }

        private Control CreateControlForConfigItem(string key, object item)
        {
            if (item == null) return null;

            var type = item.GetType();
            var valueProp = type.GetProperty("Value");
            if (valueProp == null) return null;
            
            var nameProp = type.GetProperty("Name");
            var name = nameProp?.GetValue(item)?.ToString() ?? key;
            
            var value = valueProp.GetValue(item);
            if (value == null) return null;

            var valueType = value.GetType();

            if (valueType == typeof(bool))
            {
                var check = new CheckBox
                {
                    Text = name,
                    ButtonPressed = (bool)value
                };
                
                Action<bool> handler = (pressed) => {
                    ConfigService.SetValue(key, pressed);
                };
                
                check.Toggled += (bool pressed) => handler(pressed);
                _checkHandlers[check] = handler;
                return check;
            }
            else if (valueType == typeof(int))
            {
                return CreateLabeledSpinBox(key, name, (int)value, 0, 100, 1);
            }
            else if (valueType == typeof(float) || valueType == typeof(double))
            {
                float floatValue = valueType == typeof(float) ? (float)value : (float)(double)value;
                return CreateLabeledSlider(key, name, floatValue, 0f, 1f, 0.01f);
            }
            else if (valueType == typeof(string))
            {
                return CreateLabeledLineEdit(key, name, (string)value);
            }

            return null;
        }

        private Control CreateLabeledSpinBox(string key, string name, int value, int min, int max, int step)
        {
            var container = new HBoxContainer
            {
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
            };

            var label = new Label
            {
                Text = name + ":",
                SizeFlagsHorizontal = Control.SizeFlags.Expand,
                SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
                CustomMinimumSize = new Vector2(120, 0)
            };
            container.AddChild(label);

            var spin = new SpinBox
            {
                Value = value,
                MinValue = min,
                MaxValue = max,
                Step = step,
                SizeFlagsHorizontal = Control.SizeFlags.Expand,
                CustomMinimumSize = new Vector2(100, 0)
            };
            
            Action<double> handler = (val) => {
                ConfigService.SetValue<int>(key, (int)val);
            };
            
            spin.ValueChanged += (double val) => handler(val);
            _spinHandlers[spin] = handler;
            container.AddChild(spin);

            return container;
        }

        private Control CreateLabeledSlider(string key, string name, float value, float min, float max, float step)
        {
            var container = new HBoxContainer
            {
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
                Alignment = BoxContainer.AlignmentMode.Center
            };

            var label = new Label
            {
                Text = name + ":",
                SizeFlagsHorizontal = Control.SizeFlags.Expand,
                SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
                CustomMinimumSize = new Vector2(120, 0)
            };
            container.AddChild(label);

            var slider = new HSlider
            {
                MinValue = min,
                MaxValue = max,
                Step = step,
                Value = value,
                SizeFlagsHorizontal = Control.SizeFlags.Expand,
                CustomMinimumSize = new Vector2(150, 0)
            };
            container.AddChild(slider);

            var percentLabel = new Label
            {
                Text = $"{value * 100:F0}%",
                SizeFlagsHorizontal = Control.SizeFlags.ShrinkEnd,
                SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
                CustomMinimumSize = new Vector2(60, 0),
                HorizontalAlignment = HorizontalAlignment.Right
            };
            container.AddChild(percentLabel);

            _sliderLabels[slider] = percentLabel;

            Action<double> handler = (val) => {
                float floatVal = (float)val;
                ConfigService.SetValue<float>(key, floatVal);
                percentLabel.Text = $"{floatVal * 100:F0}%";
            };
            
            slider.ValueChanged += (double val) => handler(val);
            _sliderHandlers[container] = handler;

            return container;
        }

        private Control CreateLabeledLineEdit(string key, string name, string value)
        {
            var container = new HBoxContainer
            {
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
            };

            var label = new Label
            {
                Text = name + ":",
                SizeFlagsHorizontal = Control.SizeFlags.Expand,
                SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
                CustomMinimumSize = new Vector2(120, 0)
            };
            container.AddChild(label);

            var lineEdit = new LineEdit
            {
                Text = value,
                PlaceholderText = "请输入" + name,
                SizeFlagsHorizontal = Control.SizeFlags.Expand,
                CustomMinimumSize = new Vector2(200, 0)
            };
            
            Action<string> handler = (newText) => {
                ConfigService.SetValue<string>(key, newText);
            };
            
            lineEdit.TextChanged += (string newText) => handler(newText);
            _lineEditHandlers[lineEdit] = handler;
            container.AddChild(lineEdit);

            return container;
        }

        private void UpdateControlValueFromConfig(string key, Control control)
        {
            if (control == null) return;

            if (control is CheckBox check)
            {
                bool value = ConfigService.GetValue<bool>(key, false);
                check.ButtonPressed = value;
                return;
            }

            if (control is HBoxContainer container)
            {
                foreach (var child in container.GetChildren())
                {
                    if (child is SpinBox spin)
                    {
                        int value = ConfigService.GetValue<int>(key, 0);
                        spin.Value = value;
                        return;
                    }
                    else if (child is HSlider slider)
                    {
                        float value = ConfigService.GetValue<float>(key, 0f);
                        slider.Value = value;
                        if (_sliderLabels.TryGetValue(slider, out var label))
                        {
                            label.Text = $"{value * 100:F0}%";
                        }
                        return;
                    }
                    else if (child is LineEdit lineEdit)
                    {
                        string value = ConfigService.GetValue<string>(key, string.Empty);
                        lineEdit.Text = value;
                        return;
                    }
                }
            }
        }

        // ============ 配置事件处理 ============
        private void OnConfigValueChanged(string key, Variant newValue)
        {
            if (key == "display_mode")
            {
                DisplayModeOptionButton?.Select(newValue.As<int>());
            }
            else if (key == "fps_limit")
            {
                int fps = newValue.As<int>();
                FpsLimitOptionButton?.Select(GetFpsOptionIndex(fps));
            }
            
            if (_controlMap.TryGetValue(key, out var control))
            {
                UpdateControlValueFromConfig(key, control);
            }
        }

        private void OnConfigStaged(string key, Variant newValue)
        {
            _hasUnsavedChanges = true;
        }

        // ============ 按钮功能 ============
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

        private void OnRecoverButtonPressed()
        {
            if (_isDialogOpen) return;
            CleanupDialog();
            
            var confirmDialog = CreateConfirmationDialog(
                "确认恢复",
                "确定要恢复所有设置为默认值吗？当前修改将丢失。",
                "恢复",
                () => {
                    ConfigService.ResetAllToDefaults();
                    _hasUnsavedChanges = false;
                    RefreshUI();
                    EmitSignal(SignalName.ResetRequested);
                }
            );
            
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
                
                var confirmDialog = CreateConfirmationDialog(
                    "未保存的修改",
                    "您有未保存的修改，确定要退出吗？所有更改将丢失。",
                    "退出",
                    () => {
                        ClosePage();
                    }
                );
                
                AddChild(confirmDialog);
                _currentDialog = confirmDialog;
                confirmDialog.PopupCentered();
            }
            else
            {
                ClosePage();
            }
        }

        private ConfirmationDialog CreateConfirmationDialog(string title, string text, string okText, Action onConfirmed)
        {
            var dialog = new ConfirmationDialog
            {
                Title = title,
                DialogText = text,
                OkButtonText = okText,
                CancelButtonText = "取消",
                Size = (Vector2I)new Vector2(400, 200),
                Theme = CreateDialogTheme()
            };
            
            _isDialogOpen = true;
            
            dialog.Confirmed += () => {
                onConfirmed?.Invoke();
                _isDialogOpen = false;
                CleanupDialog();
            };
            
            dialog.Canceled += () => {
                _isDialogOpen = false;
                CleanupDialog();
            };
            
            dialog.CloseRequested += () => {
                _isDialogOpen = false;
                CleanupDialog();
            };
            
            return dialog;
        }

        private Theme CreateDialogTheme()
        {
            var theme = new Theme();

            var styleBox = new StyleBoxFlat
            {
                BgColor = new Color("#000000"),
                BorderColor = new Color(0.435f, 0.765f, 0.875f),
                BorderWidthBottom = 2,
                BorderWidthTop = 2,
                BorderWidthLeft = 2,
                BorderWidthRight = 2,
                CornerRadiusBottomLeft = 8,
                CornerRadiusBottomRight = 8,
                CornerRadiusTopLeft = 8,
                CornerRadiusTopRight = 8,
                ContentMarginBottom = 10,
                ContentMarginTop = 10,
                ContentMarginLeft = 15,
                ContentMarginRight = 15,
            };
            theme.SetStylebox("panel", "Window", styleBox);
            
            return theme;
        }

        private void CleanupDialog()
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
            RefreshCurrentFpsLimit();
            
            var items = ConfigService.GetDisplayableItems();
            foreach (var (key, item) in items)
            {
                if (key == "display_mode" || key == "fps_limit") continue;
                if (_controlMap.TryGetValue(key, out var control))
                {
                    UpdateControlValueFromConfig(key, control);
                }
            }
        }

        public override void _ExitTree()
        {
            CleanupDialog();
            
            ConfigService.ConfigValueChanged -= OnConfigValueChanged;
            ConfigService.ConfigStaged -= OnConfigStaged;
            
            if (DisplayModeOptionButton != null)
                DisplayModeOptionButton.ItemSelected -= OnDisplayModeSelected;
            
            if (FpsLimitOptionButton != null)
                FpsLimitOptionButton.ItemSelected -= OnFpsLimitSelected;
            
            if (BackButton != null)
                BackButton.Pressed -= OnBackButtonPressed;
            
            if (SaveButton != null)
                SaveButton.Pressed -= OnSaveButtonPressed;
            
            if (ApplyButton != null)
                ApplyButton.Pressed -= OnApplyButtonPressed;
            
            if (RecoverButton != null)
                RecoverButton.Pressed -= OnRecoverButtonPressed;
            
            _checkHandlers.Clear();
            _spinHandlers.Clear();
            _sliderHandlers.Clear();
            _lineEditHandlers.Clear();
            _sliderLabels.Clear();
            
            base._ExitTree();
        }
    }
}